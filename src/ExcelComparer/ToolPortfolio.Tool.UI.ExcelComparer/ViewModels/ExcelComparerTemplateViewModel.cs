using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Avalonia.Controls;
using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Core.Validators;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.ExcelComparer.Models;
using ToolPortfolio.Tool.Services;


namespace ToolPortfolio.Tool.UI.ExcelComparer.ViewModels;

public partial class ExcelComparerTemplateViewModel : ObservableValidator, IDisposable
{
    private readonly IExcelHelperService _excelHelperService;
    private readonly IDialogService _dialogService;
    private readonly ILogger<ExcelComparerTemplateViewModel> _logger;

    private XLWorkbook? Workbook
    {
        get;
        set
        {
            OnPropertyChanging();
            field = value;
            OnPropertyChanged();
        }
    }

    [ObservableProperty] [CustomValidation(typeof(ExcelComparerTemplateViewModel), nameof(ValidateExcelWorksheets))]
    private ExcelWorksheetsViewModel _worksheetsViewModel = new();

    // private readonly ToolCollectionWatcher<ExcelWorksheet> _worksheetsWatcher;


    [ObservableProperty]
    [Required]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [Display(Name = "Template Name")]
    private string _name = "";

    [ObservableProperty] [FileValidator(Extension = ".xlsx", AllowEmpty = true)] [Display(Name = "Excel Template")]
    private ToolFileInfo _excelToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\ComparerTape\bucket1\9-11 ASF ADMT 2025-NQM4 1296 2.xlsx" }
#endif
        ;

    [ObservableProperty] private bool _isBusyExcelToolFile = false;


    public ExcelComparerTemplateViewModel(
        IExcelHelperService excelHelperService,
        IDialogService dialogService,
        ILogger<ExcelComparerTemplateViewModel> logger)
    {
        _excelHelperService = excelHelperService;
        _dialogService = dialogService;
        _logger = logger;

        PropertyChanged += OnPropertyChanged;
        ExcelToolFile.PropertyChanged += ExcelToolFileOnPropertyChanged;
        WorksheetsViewModel.PropertyChanged += WorksheetsViewModelOnPropertyChanged;
    }

    private void WorksheetsViewModelOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        SubmitCommand.NotifyCanExecuteChanged();
    }


    [RelayCommand]
    private async Task SelectExcelFile()
    {
        ExcelToolFile.FilePath =
            await _dialogService.SelectFileDialog("Select the Excel file", "Excel Workbook (*.xlsx)|*.xlsx");
    }

    public void SetTemplate(ExcelComparerTemplate template)
    {
        Name = template.Name;

        WorksheetsViewModel.ClearCommand.Execute(null);
        foreach (var worksheet in template.Worksheets)
        {
            ExcelWorksheetViewModel viewModel = new();
            viewModel.SetWorksheet(worksheet);
            WorksheetsViewModel.AddWorksheetCommand.Execute(viewModel);
        }
    }

    private bool CanLoadWorkbook()
    {
        ValidateAllProperties();
        return !GetErrors(nameof(ExcelToolFile)).Any();
    }

    [RelayCommand(CanExecute = nameof(CanLoadWorkbook))]
    private async Task LoadWorkbook()
    {
        if (!CanLoadWorkbook())
        {
            return;
        }

        IsBusyExcelToolFile = true;
        try
        {
            Workbook?.Dispose();
            Workbook = null;

            Workbook = await Task.Run(() => _excelHelperService.OpenFile(
                ExcelToolFile.FilePath!,
                ExcelToolFile.HasPassword ? ExcelToolFile.Password : null));
        }
        catch (Exception ex)
        {
            await _dialogService.ShowMessageBoxDialog(new ErrorMessage(ex)).ConfigureAwait(false);
        }
        finally
        {
            IsBusyExcelToolFile = false;
        }
    }

    private void ExcelToolFileOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        LoadWorkbookCommand.NotifyCanExecuteChanged();
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!e.PropertyName.EqualsIgnoreCase(nameof(Workbook)))
        {
            return;
        }

        WorksheetsViewModel.ClearCommand.Execute(null);
        if (Workbook is null)
        {
            return;
        }

        var worksheetNames = _excelHelperService.GetWorksheetNames(Workbook);
        foreach (var worksheetName in worksheetNames)
        {
            AddWorksheet(worksheetName);
        }
    }

    private void AddWorksheet(string worksheetName)
    {
        var worksheetViewModel = new ExcelWorksheetViewModel { Name = worksheetName };
        WorksheetsViewModel.AddWorksheetCommand.Execute(worksheetViewModel);
    }

    private bool CanSubmit()
    {
        ValidateAllProperties();
        return !GetErrors().Any();
    }

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private void Submit(Window window)
    {
        ExcelComparerTemplate template = new()
        {
            Name = Name,
            Worksheets = WorksheetsViewModel.Worksheets.Select(worksheetViewModel =>
                new ExcelWorksheet
                {
                    Name = worksheetViewModel.Name,
                    IgnoreWorksheet = worksheetViewModel.IgnoreWorksheet,
                    CompareData = worksheetViewModel.CompareData,
                    HasSecondaryHeader = worksheetViewModel.HasSecondaryHeader,
                    ComparerWorksheetName = worksheetViewModel.ComparerWorksheetName,
                    Headers = worksheetViewModel.Headers.Select(header =>
                        new ExcelHeader
                        {
                            Header = header.Name,
                            SecondaryHeader = header.SecondaryName,
                            RenamedHeader = worksheetViewModel.HasSecondaryHeader
                                ? new ExcelHeader
                                {
                                    Header = header.RenamedName ?? string.Empty,
                                    SecondaryHeader = header.RenamedSecondaryName,
                                }
                                : null,
                        }).ToList(),
                }).ToList()
        };

        window.Close(template);
    }

    [RelayCommand]
    private void Cancel(Window window)
    {
        window.Close(null);
    }

    public void Dispose()
    {
        PropertyChanged -= OnPropertyChanged;
        ExcelToolFile.PropertyChanged -= ExcelToolFileOnPropertyChanged;
        WorksheetsViewModel.PropertyChanged -= WorksheetsViewModelOnPropertyChanged;

        WorksheetsViewModel.Dispose();
        Workbook?.Dispose();
    }


    public static ValidationResult ValidateExcelWorksheets(ExcelWorksheetsViewModel excelWorksheets,
        ValidationContext context)
    {
        return excelWorksheets.HasErrors
            ? new ValidationResult(string.Join(Environment.NewLine, excelWorksheets.GetErrors()))
            : ValidationResult.Success!;
    }
}