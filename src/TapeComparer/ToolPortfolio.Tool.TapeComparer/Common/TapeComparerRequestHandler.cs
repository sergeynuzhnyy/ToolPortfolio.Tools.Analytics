using System.Diagnostics;
using ClosedXML.Excel;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.TapeComparer.Models;

namespace ToolPortfolio.Tool.TapeComparer.Common;

public class TapeComparerRequestHandler : IRequestHandler<TapeComparerRequest>
{
    private const string Prefix = "[TAPE COMPARER HANDLER]";
    private const string TemplateLog = "{Prefix} {Message}";
    
    private readonly IExcelHelperService _excelHelperService;
    private readonly ILogger<TapeComparerRequestHandler> _logger;

    public TapeComparerRequestHandler(
        IExcelHelperService excelHelperService,
        ILogger<TapeComparerRequestHandler> logger)
    {
        _excelHelperService = excelHelperService;
        _logger = logger;
    }

    private void Log(string message)
    {
        _logger.LogInformation(TemplateLog, Prefix, message);
    }

    public Task Handle(TapeComparerRequest request, CancellationToken cancellationToken)
    {
        return Task.Run(() => Run(request, cancellationToken), cancellationToken);
    }

    private void Run(TapeComparerRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var sw = Stopwatch.StartNew();
        Log("Start");

        if (request.Tape1ToolFile.FilePath.IsNullOrWhiteSpace()
            || request.Tape2ToolFile.FilePath.IsNullOrWhiteSpace()
            || request.ResultToolFolder.FolderPath.IsNullOrWhiteSpace())
        {
            throw new ArgumentException("First Tape, Second Tape and result folder must be specified.");
        }

        List<TapeWorksheet> firstTapeWorksheets;
        List<TapeWorksheet> secondTapeWorksheets;

        Log("Open First Tape");
        request.ProgressStatus?.Report("Open First Tape...");
        using (XLWorkbook wbTape1 = _excelHelperService.OpenFile(request.Tape1ToolFile.FilePath,
                   request.Tape1ToolFile.HasPassword ? request.Tape1ToolFile.Password : null))
        {
            firstTapeWorksheets = GetTapeDataAsync(wbTape1, request.ProgressStatus);
        }
        Log($"Worksheets loaded: {firstTapeWorksheets.Count}");

        Log("Open Second Tape");
        request.ProgressStatus?.Report("Open Second Tape...");
        using (XLWorkbook wbTape2 = _excelHelperService.OpenFile(request.Tape2ToolFile.FilePath,
                   request.Tape2ToolFile.HasPassword ? request.Tape2ToolFile.Password : null))
        {
            secondTapeWorksheets = GetTapeDataAsync(wbTape2, request.ProgressStatus);
        }
        Log($"Worksheets loaded: {secondTapeWorksheets.Count}");

        Log("Create Result Matrix file");
        request.ProgressStatus?.Report("Create Result Matrix file...");
        List<TapeLog> tapeLogs;
        using (XLWorkbook wbMatrix = new())
        {
            var wbMatrixFilePath =
                Path.Combine(request.ResultToolFolder.FolderPath, "Tape (1.X.X vs 1.Y.Y)_ChangeMatrix.xlsx");
            tapeLogs = WriteTapeComparerDataAsync(wbMatrix, firstTapeWorksheets, secondTapeWorksheets,
                request.ProgressStatus);

            wbMatrix.SaveAs(wbMatrixFilePath);
        }
        Log($"Logs created: {tapeLogs.Count}");

        Log("Create Result Logs file");
        request.ProgressStatus?.Report("Create Result Logs file...");
        using (XLWorkbook wbLogs = new())
        {
            var wbLogsFilePath =
                Path.Combine(request.ResultToolFolder.FolderPath, "Tape Change Log (1.3 vs RA).xlsx");
            WriteTapeLogAsync(wbLogs, tapeLogs);
            wbLogs.SaveAs(wbLogsFilePath);
        }
        
        sw.Stop();
        Log($"Done in {sw.Elapsed.TotalSeconds:F1} seconds");
    }

    private List<TapeWorksheet> GetTapeDataAsync(XLWorkbook workbook, IProgress<string>? progress)
    {
        // Get all worksheets
        var worksheets = workbook.Worksheets;

        // Loop through sheets
        var tapeWorksheets = new List<TapeWorksheet>();
        foreach (var worksheet in worksheets)
        {
            progress?.Report($"Loading Worksheet [{worksheet.Name}]...");

            // Init tape worksheet object
            var tapeWorksheet = new TapeWorksheet
            {
                Name = worksheet.Name,

                // Set column indices
                LoanNumberIndex = SetTapeComparerColumnsIndices(worksheet)
            };

            var range = worksheet.RangeUsed()!;

            // Loop through each column to get list of columns
            var columns = new Dictionary<string, int>();
            for (var i = 1; i <= range.LastColumnUsed().ColumnNumber(); i++)
            {
                var columnName = range.Cell(1, i).GetString().Trim();
                if (string.IsNullOrWhiteSpace(columnName))
                {
                    continue;
                }

                // Get unique column name
                var columnNameAlt = columnName;
                var k = 1;
                while (columns.ContainsKey(columnNameAlt))
                {
                    columnNameAlt = $"{columnName} ({k})";
                    k++;
                }

                // Add column to dictionary
                columns.Add(columnNameAlt, i);
            }

            // Loop through each row to get list of rows
            var rows = new List<TapeRow>();
            for (var i = 2; i <= range.LastRowUsed().RowNumber(); i++)
            {
                // Skip empty rows
                if (string.IsNullOrWhiteSpace(range.Cell(i, 1).GetString().Trim()))
                {
                    continue;
                }

                // Create column entity for each comumn
                var columnEntities = new List<TapeColumn>();
                foreach (var column in columns)
                {
                    columnEntities.Add(new TapeColumn
                    {
                        ColumnIndex = column.Value,
                        Name = column.Key,
                        Value = range.Cell(i, column.Value).GetString().Trim()
                    });
                }

                // Create row entity
                var row = new TapeRow
                {
                    RowNumber = i,
                    LoanNumber = range.Cell(i, tapeWorksheet.LoanNumberIndex).GetString().Trim(),
                    TapeColumns = columnEntities,
                };

                // Add row to list
                rows.Add(row);
            }

            // Add list of rows to worksheet
            tapeWorksheet.TapeRows = rows;

            // Add worksheet to list
            tapeWorksheets.Add(tapeWorksheet);
        }

        return tapeWorksheets;
    }

    private int SetTapeComparerColumnsIndices(IXLWorksheet worksheet)
    {
        const string loanNumber = "Loan Number";
        const string loanId = "Loan ID";
        var index = -1;

        var range = worksheet.RangeUsed();
        if (range is null)
        {
            throw new Exception($"Range not found. Worksheet name: \"{worksheet.Name}\"");
        }

        // Set column numbers
        for (var i = 1; i <= range.LastColumnUsed().ColumnNumber(); i++)
        {
            var headerValue = range.Cell(1, i).GetString().Trim();
            if (!(headerValue.EqualsIgnoreCase(loanNumber) || headerValue.EqualsIgnoreCase(loanId)))
            {
                continue;
            }

            index = i;
            break;
        }

        return index < 1
            ? throw new Exception(
                $"Unable to find \"{loanNumber}\" or \"{loanId}\" column on \"{worksheet.Name}\" worksheet")
            : index;
    }

    private List<TapeLog> WriteTapeComparerDataAsync(XLWorkbook workbook, List<TapeWorksheet> firstData,
        List<TapeWorksheet> secondData, IProgress<string>? progress)
    {
        var tapeLog = new List<TapeLog>();
        foreach (var tapeWorksheet in firstData)
        {
            var worksheet = workbook.AddWorksheet(tapeWorksheet.Name);

            // Write columns
            if (tapeWorksheet.TapeRows.Count < 1 || tapeWorksheet.TapeRows[0].TapeColumns.Count < 1)
            {
                continue;
            }

            progress?.Report($"[Matrix] [{worksheet.Name}] Writing header...");
            foreach (var column in tapeWorksheet.TapeRows[0].TapeColumns)
            {
                worksheet.Cell(1, column.ColumnIndex).Value = column.Name;
            }

            // Get the same worksheet from second data
            var dataWorksheet = tapeWorksheet;
            var secondDataWorksheet = secondData.FirstOrDefault(x => x.Name == dataWorksheet.Name);
            if (secondDataWorksheet == null)
            {
                continue;
            }

            // Write different rows
            var rowIndex = 2;
            foreach (var row in tapeWorksheet.TapeRows)
            {
                var incRow = false;

                // Get row from the second data with the same loan number
                var rowFromSecondData =
                    secondDataWorksheet.TapeRows.FirstOrDefault(x => x.LoanNumber == row.LoanNumber);
                if (rowFromSecondData == null)
                {
                    continue;
                }

                // Compare columns
                foreach (var column in row.TapeColumns)
                {
                    // Get the same column from second data
                    var columnFromSecondData = rowFromSecondData.TapeColumns.FirstOrDefault(x => x.Name == column.Name);
                    if (columnFromSecondData == null)
                    {
                        continue;
                    }

                    // Compare
                    if (CustomEqualString(column.Value, columnFromSecondData.Value))
                    {
                        continue;
                    }

                    // Write difference
                    incRow = true;
                    worksheet.Cell(rowIndex, column.ColumnIndex).Value =
                        $"{column.Value} Changed --> {columnFromSecondData.Value}";

                    // Add log
                    var existingLog = tapeLog
                        .FirstOrDefault(log => log.SheetName == worksheet.Name &&
                                               log.Column == column.Name &&
                                               log.OldValue == column.Value &&
                                               log.NewValue == columnFromSecondData.Value);

                    if (existingLog != null)
                    {
                        existingLog.LoanNumbers.Add(row.LoanNumber);
                    }
                    else
                    {
                        tapeLog.Add(new TapeLog()
                        {
                            LoanNumbers = [row.LoanNumber],
                            SheetName = worksheet.Name,
                            Column = column.Name,
                            OldValue = column.Value,
                            NewValue = columnFromSecondData.Value,
                        });
                    }
                }

                // Increase row if there were difference
                if (incRow)
                {
                    if (tapeWorksheet.LoanNumberIndex > 0)
                        worksheet.Cell(rowIndex, tapeWorksheet.LoanNumberIndex).Value = $"{row.LoanNumber}";
                    rowIndex++;
                }
            }

            // Delete empty columns
            RemoveEmptyColumns(worksheet);
        }

        return tapeLog;
    }

    private void WriteTapeLogAsync(XLWorkbook workbook, List<TapeLog> tapeLog)
    {
        var worksheet = workbook.AddWorksheet("Change Log");
        var date = DateTime.Now;

        // Write header
        worksheet.Cell(1, 1).Value = "№";
        worksheet.Cell(1, 2).Value = "Loan Number";
        worksheet.Cell(1, 3).Value = "Tab";
        worksheet.Cell(1, 4).Value = "Column";
        worksheet.Cell(1, 5).Value = "Old Value";
        worksheet.Cell(1, 6).Value = "New Value";
        worksheet.Cell(1, 7).Value = "Date";
        worksheet.Cells("A1:G1").Style.Fill.PatternType = XLFillPatternValues.Solid;
        worksheet.Cells("A1:G1").Style.Fill.BackgroundColor = XLColor.Green;

        // Width
        worksheet.Column(1).Width = 5;
        worksheet.Column(2).Width = 30;
        worksheet.Column(3).Width = 15;
        worksheet.Column(4).Width = 40;
        worksheet.Column(5).Width = 35;
        worksheet.Column(6).Width = 35;
        worksheet.Column(7).Width = 10;

        // Write data
        for (var i = 0; i < tapeLog.Count; i++)
        {
            var column = 2 + i;
            var tapeRow = tapeLog[i];

            worksheet.Cell(column, 1).Value = $"{i + 1}";
            worksheet.Cell(column, 2).Value = $"{string.Join(", ", tapeRow.LoanNumbers)}";
            worksheet.Cell(column, 3).Value = $"{tapeRow.SheetName}";
            worksheet.Cell(column, 4).Value = $"{tapeRow.Column}";
            worksheet.Cell(column, 5).Value = $"{tapeRow.OldValue}";
            worksheet.Cell(column, 6).Value = $"{tapeRow.NewValue}";
            worksheet.Cell(column, 7).Value = $"{date:MM/dd/yyyy}";

            worksheet.Cell(column, 1).Style.Font.Bold = true;
        }
    }

    private bool CustomEqualString(string source, string target)
    {
        var sourceChanged = string.IsNullOrWhiteSpace(source) ? "" : source;
        var targetChanged = string.IsNullOrWhiteSpace(target) ? "" : target;
        if (sourceChanged == targetChanged)
        {
            return true;
        }

        if (source == "0" && targetChanged == "")
        {
            return true;
        }

        return false;
    }

    private void RemoveEmptyColumns(IXLWorksheet worksheet)
    {
        try
        {
            var range = worksheet.RangeUsed();
            if (range is null)
            {
                return;
            }

            var emptyColIndexes = new List<int>();
            for (var curCol = range.FirstColumnUsed().ColumnNumber();
                 curCol <= range.LastColumnUsed().ColumnNumber();
                 curCol++)
            {
                var valueFound = false;
                for (var curRow = 2; curRow <= range.LastRowUsed().RowNumber(); curRow++)
                {
                    if (worksheet.Cell(curRow, curCol).GetString().IsNullOrWhiteSpace())
                    {
                        continue;
                    }

                    valueFound = true;
                    break;
                }

                if (!valueFound)
                {
                    emptyColIndexes.Add(curCol);
                }
            }

            if (emptyColIndexes.Count <= 0)
            {
                return;
            }

            for (var i = emptyColIndexes.Count - 1; i >= 0; i--)
            {
                worksheet.Column(emptyColIndexes[i]).Delete();
            }
        }
        catch
        {
            /* ignored */
        }
    }
}