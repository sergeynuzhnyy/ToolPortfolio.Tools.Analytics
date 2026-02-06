using System.Data;
using System.Diagnostics;
using ClosedXML.Excel;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Contracts.Models.ToolObject;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.ExcelComparer.Models;
using Path = System.IO.Path;

namespace ToolPortfolio.Tool.ExcelComparer.Common;

public class ExcelComparerRequestHandler : IRequestHandler<ExcelComparerRequest>
{
    private const string Prefix = "[EXCEL COMPARER HANDLER]";
    private const string TemplateLog = "{Prefix} {Message}";

    private readonly IExcelHelperService _excelHelperService;
    private readonly ILogger<ExcelComparerRequestHandler> _logger;

    public ExcelComparerRequestHandler(
        IExcelHelperService excelHelperService,
        ILogger<ExcelComparerRequestHandler> logger)
    {
        _excelHelperService = excelHelperService;
        _logger = logger;
    }

    private void Log(string message)
    {
        _logger.LogInformation(TemplateLog, Prefix, message);
    }

    public Task Handle(ExcelComparerRequest request, CancellationToken cancellationToken)
    {
        return Task.Run(() => Run(request, cancellationToken), cancellationToken);
    }

    private void Run(ExcelComparerRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sw = Stopwatch.StartNew();
        Log("Start");

        var toolFileExcel1 = request.Tape1ToolFile;
        var toolFileExcel2 = request.Tape2ToolFile;
        var settings = request.Settings;
        var stringComparison = settings.IgnoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var stringComparer = settings.IgnoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
        List<Exception> errors = [];

        if (toolFileExcel1.FilePath.IsNullOrWhiteSpace()
            || toolFileExcel2.FilePath.IsNullOrWhiteSpace()
            || request.ResultToolFolder.FolderPath.IsNullOrWhiteSpace())
        {
            throw new ArgumentException("Excel files and result folder must be specified");
        }

        var template = settings.TemplateComparer switch
        {
            TemplateComparerEnum.Asf => ExcelComparerTemplate.Asf,
            TemplateComparerEnum.Maxwell => ExcelComparerTemplate.Maxwell,
            TemplateComparerEnum.Mission => ExcelComparerTemplate.Mission,
            TemplateComparerEnum.Opus => ExcelComparerTemplate.Opus,
            TemplateComparerEnum.Clarifii => ExcelComparerTemplate.Clarifii,
            TemplateComparerEnum.Custom => settings.Template,
            _ => throw new Exception("Unknown template comparer")
        };

        if (template is null)
        {
            throw new ArgumentException("Template must be specified for non-ASF files");
        }

        Dictionary<ExcelWorksheet, ExcelTable> toolTablesExcel1 = [];
        Dictionary<ExcelWorksheet, ExcelTable> toolTablesExcel2 = [];
        var defaultToolConfig = ToolConfig.Default;

        Log("Open First file");
        request.ProgressStatus?.Report("Open First file...");
        using (XLWorkbook wbExcel1 = _excelHelperService.OpenFile(toolFileExcel1.FilePath,
                   toolFileExcel1.HasPassword ? toolFileExcel1.Password : null))
        {
            Dictionary<ExcelWorksheet, IXLWorksheet?> worksheets = [];
            foreach (var wsTemplate in template.Worksheets)
            {
                var wsExcel = wbExcel1.Worksheets
                    .FirstOrDefault(wsName =>
                        wsTemplate.ComparerWorksheetName
                            .GetComparer(wsTemplate.Name, stringComparison)
                            .Invoke(wsName.Name));
                worksheets.Add(wsTemplate, wsExcel);
            }

            Log($"Number of worksheets in the first file: {worksheets.Count}");

            var wsNulls = worksheets
                .Where(ws => ws.Value is null && !ws.Key.IgnoreWorksheet)
                .Select(ws => ws.Key)
                .ToList();
            if (!settings.IgnoreMissingWorksheets && wsNulls.Count > 0)
            {
                var missingWorksheetsString = string.Join(
                    "', '",
                    wsNulls.Select(ws => ws.Name));
                var extraWorksheets = wbExcel1.Worksheets.Select(ws => ws.Name)
                    .Distinct().ToHashSet()
                    .Except(worksheets.Keys.Select(ws => ws.Name).Distinct().ToHashSet())
                    .ToList();
                var extraWorksheetsString = string.Join("', '", extraWorksheets);

                throw new Exception(
                    $"The worksheets in the file '{toolFileExcel1.FileName}' do not match the template{Environment.NewLine}" +
                    $"Missing: [ '{missingWorksheetsString}' ].{Environment.NewLine}" +
                    $"Extra: [ '{extraWorksheetsString}' ].");
            }

            if (!settings.IgnoreOrderWorksheets)
            {
                var currentPosition = -1;
                foreach (var wsTemplate in template.Worksheets)
                {
                    if (worksheets[wsTemplate] is { } wsExcel)
                    {
                        if (wsExcel.Position <= currentPosition)
                        {
                            throw new Exception("Worksheet order does not match the template");
                        }

                        currentPosition = wsExcel.Position;
                    }
                }
            }

            Log("Load worksheets data from the first file");
            foreach (var (worksheetTemplate, worksheet) in worksheets.Where(ws => ws.Value is not null))
            {
                cancellationToken.ThrowIfCancellationRequested();

                request.ProgressStatus?.Report($"[First excel] Load worksheet \"{worksheet!.Name}\"...");

                HashSet<ToolField> primaryFields = [];
                Dictionary<ToolField, ToolField> renameFields = [];
                ExcelTable table = new(worksheet!.Name)
                {
                    TitleFirstColumnMainHeader = worksheetTemplate.Headers.Select(header => header.Header).ToArray(),
                    PrimaryFields = primaryFields,
                    RenameFields = renameFields,
                    HasSecondaryHeader = worksheetTemplate.HasSecondaryHeader,
                    TitleFirstColumnSecondaryHeader = worksheetTemplate.HasSecondaryHeader
                        ? worksheetTemplate.Headers.Select(header => header.SecondaryHeader ?? string.Empty).ToArray()
                        : [],
                    ToolConfig = new ToolConfig
                    {
                        ColumnsSeparator = defaultToolConfig.ColumnsSeparator,
                        WithoutData = settings.CompareOnlyScheme
                    }
                };

                worksheetTemplate.Headers.ToList().ForEach(header =>
                {
                    var field = new ToolField(table, header.Header,
                        secondaryHeader: header.SecondaryHeader ?? string.Empty);
                    primaryFields.Add(field);
                    if (header.RenamedHeader is null)
                    {
                        return;
                    }

                    var renamedField = new ToolField(table, header.RenamedHeader.Header,
                        secondaryHeader: header.RenamedHeader.SecondaryHeader ?? string.Empty);
                    primaryFields.Add(renamedField);
                    renameFields.Add(field, renamedField);
                });
                _excelHelperService.FillData(worksheet, table);
                toolTablesExcel1.Add(worksheetTemplate, table);
            }
        }

        Log("Open Second file");
        request.ProgressStatus?.Report("Open Second file...");
        using (XLWorkbook wbExcel2 = _excelHelperService.OpenFile(toolFileExcel2.FilePath,
                   toolFileExcel2.HasPassword ? toolFileExcel2.Password : null))
        {
            Dictionary<ExcelWorksheet, IXLWorksheet?> worksheets = [];
            foreach (var wsTemplate in template.Worksheets)
            {
                var wsExcel = wbExcel2.Worksheets
                    .FirstOrDefault(wsName =>
                        wsTemplate.ComparerWorksheetName
                            .GetComparer(wsTemplate.Name, stringComparison)
                            .Invoke(wsName.Name));
                worksheets.Add(wsTemplate, wsExcel);
            }

            Log($"Number of worksheets in the second file: {worksheets.Count}");

            var wsNulls = worksheets
                .Where(ws => ws.Value is null && !ws.Key.IgnoreWorksheet)
                .Select(ws => ws.Key)
                .ToList();
            if (!settings.IgnoreMissingWorksheets && wsNulls.Count > 0)
            {
                var missingWorksheetsString = string.Join(
                    "', '",
                    wsNulls.Select(ws => ws.Name));
                var extraWorksheets = wbExcel2.Worksheets.Select(ws => ws.Name)
                    .Distinct().ToHashSet()
                    .Except(worksheets.Keys.Select(ws => ws.Name).Distinct().ToHashSet())
                    .ToList();
                var extraWorksheetsString = string.Join("', '", extraWorksheets);

                throw new Exception(
                    $"The worksheets in the file '{toolFileExcel2.FileName}' do not match the template{Environment.NewLine}" +
                    $"Missing: [ '{missingWorksheetsString}' ].{Environment.NewLine}" +
                    $"Extra: [ '{extraWorksheetsString}' ].");
            }

            if (!settings.IgnoreOrderWorksheets)
            {
                var currentPosition = -1;
                foreach (var wsTemplate in template.Worksheets)
                {
                    if (worksheets[wsTemplate] is { } wsExcel)
                    {
                        if (wsExcel.Position <= currentPosition)
                        {
                            throw new Exception("Worksheet order does not match the template");
                        }

                        currentPosition = wsExcel.Position;
                    }
                }
            }

            Log("Load worksheets data from the second file");
            foreach (var (worksheetTemplate, worksheet) in worksheets.Where(ws => ws.Value is not null))
            {
                request.ProgressStatus?.Report($"[Second file] Load worksheet \"{worksheet!.Name}\"...");

                HashSet<ToolField> primaryFields = [];
                Dictionary<ToolField, ToolField> renameFields = [];
                ExcelTable table = new(worksheet!.Name)
                {
                    TitleFirstColumnMainHeader = worksheetTemplate.Headers.Select(header => header.Header).ToArray(),
                    PrimaryFields = primaryFields,
                    RenameFields = renameFields,
                    HasSecondaryHeader = worksheetTemplate.HasSecondaryHeader,
                    TitleFirstColumnSecondaryHeader = worksheetTemplate.HasSecondaryHeader
                        ? worksheetTemplate.Headers.Select(header => header.SecondaryHeader ?? string.Empty).ToArray()
                        : [],
                    ToolConfig = new ToolConfig
                    {
                        ColumnsSeparator = defaultToolConfig.ColumnsSeparator,
                        WithoutData = settings.CompareOnlyScheme
                    }
                };
                worksheetTemplate.Headers.ToList().ForEach(header =>
                {
                    var field = new ToolField(table, header.Header,
                        secondaryHeader: header.SecondaryHeader ?? string.Empty);
                    primaryFields.Add(field);
                    if (header.RenamedHeader is null)
                    {
                        return;
                    }

                    var renamedField = new ToolField(table, header.RenamedHeader.Header,
                        secondaryHeader: header.RenamedHeader.SecondaryHeader ?? string.Empty);
                    primaryFields.Add(renamedField);
                    renameFields.Add(field, renamedField);
                });

                _excelHelperService.FillData(worksheet, table);
                toolTablesExcel2.Add(worksheetTemplate, table);
            }
        }

        if (errors.Count > 0)
        {
            throw new AggregateException(errors);
        }

        var templateWorksheetsData = toolTablesExcel1.Keys
            .Intersect(toolTablesExcel2.Keys)
            .IntersectBy(template.Worksheets
                    .Where(ws => !ws.IgnoreWorksheet)
                    .Select(ws => ws.Name),
                worksheet => worksheet.Name,
                stringComparer)
            .ToList();

        Log("Compare Headers");
        request.ProgressStatus?.Report("Compare Headers...");
        foreach (var worksheetTemplate in templateWorksheetsData)
        {
            var fields1 = toolTablesExcel1[worksheetTemplate].Fields
                .Select(field => field.GetColumnName(toolTablesExcel1[worksheetTemplate].ToolConfig))
                .ToList();
            var fields2 = toolTablesExcel2[worksheetTemplate].Fields
                .Select(field => field.GetColumnName(toolTablesExcel2[worksheetTemplate].ToolConfig))
                .ToList();
            var fields1HashSet = fields1.Distinct().ToHashSet(stringComparer);
            var fields2HashSet = fields2.Distinct().ToHashSet(stringComparer);

            var hasError = false;

            if (!fields1HashSet.SetEquals(fields2HashSet))
            {
                var oneMinusTwo = $"'{string.Join("', '", fields1HashSet.Except(fields2HashSet))}'";
                var twoMinusOne = $"'{string.Join("', '", fields2HashSet.Except(fields1HashSet))}'";

                errors.Add(new Exception(
                    $"Headers on the worksheet '{worksheetTemplate.Name}' do not match.{Environment.NewLine}" +
                    $"Missing in '{toolFileExcel1.FileName}': [ {twoMinusOne} ].{Environment.NewLine}" +
                    $"Missing in '{toolFileExcel2.FileName}': [ {oneMinusTwo} ]."));
                hasError = true;
            }

            if (!settings.IgnoreOrderColumns && !hasError && !fields1.SequenceEqual(fields2, stringComparer))
            {
                errors.Add(new Exception("Headers order on the worksheet does not match"));
            }
        }

        if (errors.Count > 0)
        {
            throw new AggregateException(errors);
        }

        if (settings.CompareOnlyScheme)
        {
            sw.Stop();
            Log($"Done in {sw.Elapsed.TotalSeconds:F1} seconds");
            return;
        }

        Dictionary<ExcelWorksheet, Dictionary<int, ToolObject>> tablesExcel1 = [];
        Dictionary<ExcelWorksheet, Dictionary<int, ToolObject>> tablesExcel2 = [];

        Log("Compare Data by Primary Headers");
        request.ProgressStatus?.Report("Compare Data by Primary Headers...");
        foreach (var worksheetTemplate in templateWorksheetsData)
        {
            request.ProgressStatus?.Report($"Get Data from '{worksheetTemplate.Name}' by Primary Headers...");

            var excel1 = toolTablesExcel1[worksheetTemplate];
            var excel2 = toolTablesExcel2[worksheetTemplate];

            Dictionary<int, ToolObject> valuesDict1 = [];
            Dictionary<int, ToolObject> valuesDict2 = [];

            List<int> valuesHashes1 = [];
            List<int> valuesHashes2 = [];

            var fields1 = excel1.Fields.Select(field => field.GetColumnName(excel1.ToolConfig)).ToArray();
            if (!worksheetTemplate.Headers
                    .Select(header =>
                        ToolField.GetColumnName(excel1, excel1.ToolConfig, header.ActualHeader,
                            header.ActualSecondaryHeader))
                    .All(header => fields1.Contains(header, stringComparer)))
            {
                errors.Add(new Exception($"Primary headers not found on the worksheet [{excel1.Name}] " +
                                         $"in the file '{toolFileExcel1.FileName}'"));
            }

            var fields2 = excel2.Fields.Select(field => field.GetColumnName(excel2.ToolConfig)).ToArray();
            if (!worksheetTemplate.Headers
                    .Select(header =>
                        ToolField.GetColumnName(excel2, excel2.ToolConfig, header.ActualHeader,
                            header.ActualSecondaryHeader))
                    .All(header => fields2.Contains(header, stringComparer)))
            {
                errors.Add(new Exception($"Primary headers not found on the worksheet [{excel2.Name}] " +
                                         $"in the file '{toolFileExcel2.FileName}'"));
            }

            if (errors.Count > 0)
            {
                continue;
            }

            var headersExcel1 = worksheetTemplate.Headers
                .Select(header =>
                    new ToolField(excel1, header.ActualHeader,
                        secondaryHeader: header.ActualSecondaryHeader ?? string.Empty))
                .ToArray();

            var headersExcel2 = worksheetTemplate.Headers
                .Select(header =>
                    new ToolField(excel2, header.ActualHeader,
                        secondaryHeader: header.ActualSecondaryHeader ?? string.Empty))
                .ToArray();

            foreach (var row in excel1)
            {
                HashCode hc = new();
                foreach (var header in headersExcel1)
                {
                    hc.Add(row[header], stringComparer);
                }

                if (!valuesDict1.TryAdd(hc.ToHashCode(), row))
                {
                    errors.Add(new Exception(
                        $"Duplicate primary headers [ {string.Join(", ", headersExcel1.Select(header => $"('{header}' = '{row[header]}')"))} ] "
                        + $"on the worksheet [{excel1.Name}] "
                        + $"in the file '{toolFileExcel1.FileName}'"));
                }
                else if (errors.Count == 0)
                {
                    valuesHashes1.Add(hc.ToHashCode());
                }
            }

            foreach (var row in excel2)
            {
                HashCode hc = new();
                foreach (var header in headersExcel2)
                {
                    hc.Add(row[header], stringComparer);
                }

                if (!valuesDict2.TryAdd(hc.ToHashCode(), row))
                {
                    errors.Add(new Exception(
                        $"Duplicate primary headers [ {string.Join(", ", headersExcel2.Select(header => $"('{header}' = '{row[header]}')"))} ] "
                        + $"on the worksheet [{excel2.Name}] "
                        + $"in the file '{toolFileExcel2.FileName}'"));
                }
                else if (errors.Count == 0)
                {
                    valuesHashes2.Add(hc.ToHashCode());
                }
            }

            if (errors.Count > 0)
            {
                throw new AggregateException(errors);
            }

            var keys1 = valuesDict1.Keys.ToHashSet();
            var keys2 = valuesDict2.Keys.ToHashSet();
            if (!settings.IgnoreMissingValues && !keys1.SetEquals(keys2))
            {
                var oneMinusTwoEnumerable = keys1.Except(keys2).Take(11).ToArray();
                var twoMinusOneEnumerable = keys2.Except(keys1).Take(11).ToArray();
                var oneMinusTwo = $"{string.Join(", ", oneMinusTwoEnumerable.Take(5).Select(hash =>
                    $"[ {string.Join(", ", headersExcel1.Select(header => $"('{header}' = '{valuesDict1[hash][header]}')"))} ]"))}" +
                                  $"{(oneMinusTwoEnumerable.Length > 5 ? " and other" : "")}";
                var twoMinusOne = $"{string.Join("', '", twoMinusOneEnumerable.Take(5).Select(hash =>
                    $"[ {string.Join(", ", headersExcel2.Select(header => $"('{header}' = '{valuesDict2[hash][header]}')"))} ]"))}" +
                                  $"{(twoMinusOneEnumerable.Length > 5 ? " and other" : "")}";

                throw new Exception($"Rows do not match.{Environment.NewLine}" +
                                    $"Missing in '{toolFileExcel1.FileName}': {{ {twoMinusOne} }}.{Environment.NewLine}" +
                                    $"Missing in '{toolFileExcel2.FileName}': {{ {oneMinusTwo} }}.");
            }

            if (!settings.IgnoreOrderValues && !valuesHashes1.SequenceEqual(valuesHashes2))
            {
                throw new Exception($"Rows order does not match on the worksheet [{excel2.Name}]");
            }

            tablesExcel1.Add(worksheetTemplate, valuesDict1);
            tablesExcel2.Add(worksheetTemplate, valuesDict2);
        }

        if (errors.Count > 0)
        {
            throw new AggregateException(errors);
        }

        Log("Compare Data");
        request.ProgressStatus?.Report("Compare Data...");
        List<ToolComparerLog> logs = [];
        foreach (var worksheetTemplate in templateWorksheetsData)
        {
            request.ProgressStatus?.Report($"Compare Data from '{worksheetTemplate.Name}'...");

            var excel1 = toolTablesExcel1[worksheetTemplate];
            var excel2 = toolTablesExcel2[worksheetTemplate];

            var table1 = tablesExcel1[worksheetTemplate];
            var table2 = tablesExcel2[worksheetTemplate];

            var headers1 = excel1.Fields.ToDictionary(field => field.GetColumnName(excel1.ToolConfig));
            var headers2 = excel2.Fields.ToDictionary(field => field.GetColumnName(excel2.ToolConfig));
            var headers = headers1.Keys.Intersect(headers2.Keys, stringComparer).ToList();

            var hashes1 = table1.Keys;
            var hashes2 = table2.Keys;
            var keys = hashes1.Intersect(hashes2).ToList();

            foreach (var key in keys)
            {
                var object1 = table1[key];
                var object2 = table2[key];

                foreach (var header in headers)
                {
                    var field1 = headers1[header];
                    var field2 = headers2[header];

                    var value1 = object1[field1].Replace("\r\n", "\n");
                    var value2 = object2[field2].Replace("\r\n", "\n");

                    if (!value1.Equals(value2, stringComparison))
                    {
                        logs.Add(new ToolComparerLog
                        {
                            Hash = key,
                            Worksheet = worksheetTemplate,
                            Header = worksheetTemplate.HasSecondaryHeader
                                ? $"{field1.SecondaryHeader} ({field1.Header})"
                                : field1.Header,
                            ToolTable1 = excel1,
                            ToolTable2 = excel2,
                            ToolField1 = field1,
                            ToolField2 = field2,
                            ToolObject1 = object1,
                            ToolObject2 = object2,
                            OldValue = object1[field1],
                            NewValue = object2[field2]
                        });
                    }
                }
            }
        }

        Log("Log grouping");
        request.ProgressStatus?.Report("Log grouping...");
        var currentLogNumber = 1;
        ToolExcelLog toolLogs = new()
        {
            // HasSecondaryHeader = template.Worksheets.Any(worksheet => worksheet.HasSecondaryHeader),
            PrimaryFields = []
        };

        List<ToolField> primaryLogFields = [];
        foreach (var worksheet in template.Worksheets)
        {
            foreach (var header in worksheet.Headers)
            {
                var field = new ToolField(
                    toolLogs,
                    header.ActualHeader,
                    secondaryHeader: header.ActualSecondaryHeader ?? string.Empty);
                if (toolLogs.PrimaryFields.Add(field))
                {
                    primaryLogFields.Add(field);
                }
            }
        }

        toolLogs.SetData(new DataTable(toolLogs.Name));
        toolLogs.AddField("№");
        foreach (var field in primaryLogFields)
        {
            toolLogs.AddField(field);
        }

        toolLogs.AddField("Tab");
        toolLogs.AddField("Column");
        toolLogs.AddField("Old Value");
        toolLogs.AddField("New Value");
        toolLogs.AddField("Date");

        var currentDate = DateTime.Now.ToString("MM/dd/yyyy");
        var groupedLogs = logs
            .GroupBy(log => new
            {
                log.Worksheet.Name,
                log.Header,
                log.OldValue,
                log.NewValue
            }).ToList();
        groupedLogs.ForEach(group =>
        {
            List<Dictionary<ToolField, string>> fieldGroup = group.Select(item =>
            {
                Dictionary<ToolField, string> fieldsWithValues = new();
                foreach (var field in primaryLogFields)
                {
                    var value = item.ToolTable1.HasField(field.Header, field.SecondaryHeader)
                        ? item.ToolObject1[field.Header, field.SecondaryHeader]
                        : string.Empty;
                    fieldsWithValues.Add(field, value);
                }

                return fieldsWithValues;
            }).ToList();
            List<Dictionary<ToolField, string>> primaryValues = [];

            if (fieldGroup.Count > 1)
            {
                foreach (var primaryLogField in primaryLogFields)
                {
                    var fieldsForGrouping = primaryLogFields.Except([primaryLogField]).ToList();
                    var groupByFields = fieldGroup
                        .Where(item => !string.IsNullOrWhiteSpace(item[primaryLogField]))
                        .GroupBy(item =>
                        {
                            HashCode hc = new();
                            foreach (var field in fieldsForGrouping)
                            {
                                hc.Add(item[field], stringComparer);
                            }

                            return hc.ToHashCode();
                        })
                        .ToArray();

                    primaryValues.AddRange(groupByFields
                        .Where(grouping => grouping.Count() > 1)
                        .Select(grouping =>
                        {
                            var item = grouping.First();
                            item[primaryLogField] = string.Join(", ", grouping.Select(g => g[primaryLogField]));
                            return item;
                        }));

                    fieldGroup = fieldGroup.Where(item => string.IsNullOrWhiteSpace(item[primaryLogField])).ToList();
                    fieldGroup.AddRange(groupByFields
                        .Where(grouping => grouping.Count() == 1)
                        .Select(grouping => grouping.First()));

                    if (fieldGroup is { Count: 0 or 1 })
                    {
                        break;
                    }
                }
            }

            primaryValues.AddRange(fieldGroup);

            foreach (var values in primaryValues)
            {
                // toolLogs
                var toolObject = toolLogs.NewToolObject();
                toolObject["№"] = (currentLogNumber++).ToString();
                foreach (var value in values)
                {
                    toolObject[value.Key] = value.Value;
                }

                toolObject["Tab"] = group.Key.Name;
                toolObject["Column"] = group.Key.Header;
                toolObject["Old Value"] = group.Key.OldValue;
                toolObject["New Value"] = group.Key.NewValue;
                toolObject["Date"] = currentDate;

                toolLogs.AddToolObject(toolObject);
            }
        });


        Log("Prepare logs for output");
        request.ProgressStatus?.Report("Prepare logs for output...");
        Dictionary<ExcelWorksheet, ExcelTable> changeMatrices = [];
        Dictionary<ExcelWorksheet, ToolComparerLog[]> logsGrouped = logs
            .GroupBy(log => log.Worksheet)
            .ToDictionary(group => group.Key, group => group.ToArray());
        foreach (var groupLogs in logsGrouped)
        {
            var worksheet = groupLogs.Key;
            var toolComparerLogs = groupLogs.Value;
            ExcelTable excelTable = new(worksheet.Name)
            {
                PrimaryFields = [],
                HasSecondaryHeader = worksheet.HasSecondaryHeader
            };
            changeMatrices.Add(worksheet, excelTable);
            List<ToolField> primaryMatrixFields = [];
            foreach (var header in worksheet.Headers)
            {
                var field = new ToolField(
                    excelTable,
                    header.ActualHeader,
                    secondaryHeader: header.ActualSecondaryHeader ?? string.Empty);
                primaryMatrixFields.Add(field);
                excelTable.PrimaryFields.Add(field);
            }

            excelTable.SetData(new DataTable(worksheet.Name));
            foreach (var field in primaryMatrixFields)
            {
                excelTable.AddField(field);
            }

            var fields = toolComparerLogs.Select(log => log.ToolField1).Distinct().ToList();
            fields.ForEach(header =>
                excelTable.AddField(new ToolField(excelTable, header.Header, secondaryHeader: header.SecondaryHeader)));

            var worksheetGroupedLogs = toolComparerLogs.GroupBy(log => log.Hash).ToList();
            worksheetGroupedLogs.ForEach(group =>
            {
                var rowLog = excelTable.NewToolObject();
                var firstLog = group.First();
                foreach (var field in primaryMatrixFields)
                {
                    var primaryValue = firstLog.ToolObject1[field.Header, field.SecondaryHeader];
                    rowLog[field] = primaryValue;
                }

                foreach (var log in group)
                {
                    var header = log.ToolField1.Header;
                    var secondaryHeader = log.ToolField1.SecondaryHeader;
                    var oldValue = log.OldValue;
                    var newValue = log.NewValue;
                    rowLog[header, secondaryHeader] = $"{oldValue} Changed --> {newValue}";
                }

                excelTable.AddToolObject(rowLog);
            });
        }

        Log("Save ChangeMatrix Results");
        request.ProgressStatus?.Report("Save ChangeMatrix Results...");

        var changeMatricesFilename =
            Path.Combine(request.ResultToolFolder.FolderPath, "Tape (1.X.X vs 1.Y.Y)_ChangeMatrix.xlsx");
        using XLWorkbook wbChangeMatrices = new();
        foreach (var name in templateWorksheetsData.Select(worksheet => worksheet.Name))
        {
            wbChangeMatrices.Worksheets.Add(name);
        }

        foreach (var changeMatrix in changeMatrices)
        {
            _excelHelperService.InsertData(wbChangeMatrices, changeMatrix.Value, new InsertDataConfig
            {
                Options = TableOptions.WithHeaders,
                Rewrite = true
            });
        }

        wbChangeMatrices.SaveAs(changeMatricesFilename);


        Log("Save Log Results");
        request.ProgressStatus?.Report("Save Log Results...");

        var logsFilename = Path.Combine(request.ResultToolFolder.FolderPath, "Tape Change Log (1.3 vs RA).xlsx");
        using XLWorkbook wbLogs = new();
        _excelHelperService.InsertData(wbLogs, toolLogs, new InsertDataConfig
        {
            Options = TableOptions.WithStyles | TableOptions.WithFormats | TableOptions.WithHeaders
        });

        wbLogs.SaveAs(logsFilename);

        sw.Stop();
        Log($"Done in {sw.Elapsed.TotalSeconds:F1} seconds");
    }
}