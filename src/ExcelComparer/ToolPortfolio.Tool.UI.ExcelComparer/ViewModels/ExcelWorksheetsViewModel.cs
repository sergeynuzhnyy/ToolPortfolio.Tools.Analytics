using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToolPortfolio.Contracts.Models;

namespace ToolPortfolio.Tool.UI.ExcelComparer.ViewModels;

public partial class ExcelWorksheetsViewModel : ObservableValidator, IDisposable
{
    private ObservableCollection<ExcelWorksheetViewModel> _worksheets = [];
    [CustomValidation(typeof(ExcelWorksheetsViewModel), nameof(ValidateExcelWorksheets))]
    public ReadOnlyObservableCollection<ExcelWorksheetViewModel> Worksheets { get; }
    private ToolCollectionWatcher<ExcelWorksheetViewModel> _watcher;
    
    public ExcelWorksheetsViewModel()
    {
        Worksheets = new ReadOnlyObservableCollection<ExcelWorksheetViewModel>(_worksheets);
        _watcher = new ToolCollectionWatcher<ExcelWorksheetViewModel>(Worksheets);
        _watcher.CollectionChanged += OnWorksheetsChanged;
        ValidateProperty(Worksheets, nameof(Worksheets));
    }

    private void OnWorksheetsChanged(object? sender, PropertyChangedEventArgs e)
    {
        ValidateProperty(Worksheets, nameof(Worksheets));
    }
    
    [RelayCommand]
    private void AddWorksheet(ExcelWorksheetViewModel worksheet)
    {
        if (Worksheets.Any(worksheetViewModel => worksheetViewModel.Name
                .Equals(worksheet.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }
        
        _worksheets.Add(worksheet);
        ValidateProperty(Worksheets, nameof(Worksheets));
    }

    [RelayCommand]
    private void RemoveWorksheet(ExcelWorksheetViewModel worksheet)
    {
        _worksheets.Remove(worksheet);
        ValidateProperty(Worksheets, nameof(Worksheets));
    }

    [RelayCommand]
    private void Clear()
    {
        _worksheets.Clear();
        ValidateProperty(Worksheets, nameof(Worksheets));
    }

    public void Dispose()
    {
        foreach (var worksheet in Worksheets)
        {
            worksheet.Dispose();
        }
        _watcher.CollectionChanged -= OnWorksheetsChanged;
        _watcher.Dispose();
    }

    public static ValidationResult ValidateExcelWorksheets(object? _, ValidationContext context)
    {
        return context.ObjectInstance is ExcelWorksheetsViewModel viewModel
               && (viewModel.Worksheets.Count == 0
                   || viewModel.Worksheets.Any(worksheet => worksheet.HasErrors))
            ? new ValidationResult("Worksheet(s) has errors.")
            : ValidationResult.Success!;
    }
}