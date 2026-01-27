using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Tool.ExcelComparer.Models;

namespace ToolPortfolio.Tool.UI.ExcelComparer.ViewModels;

public partial class ExcelWorksheetViewModel : ObservableValidator, IDisposable
{
    [ObservableProperty] [NotifyDataErrorInfo] [Required]
    private string _name = string.Empty;

    [ObservableProperty] private bool _ignoreWorksheet = false;
    [ObservableProperty] private bool _compareData = true;
    [ObservableProperty] private bool _hasSecondaryHeader = false;
    [ObservableProperty] private DataComparer _comparerWorksheetName = DataComparer.StartsWith;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(AddHeaderCommand))]
    private string _currentHeader = string.Empty;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(AddHeaderCommand))]
    private string _currentSecondaryHeader = string.Empty;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(AddHeaderCommand))]
    private string _currentRenamedHeader = string.Empty;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(AddHeaderCommand))]
    private string _currentRenamedSecondaryHeader = string.Empty;
    
    private ObservableCollection<Header> _headers = [];
    [CustomValidation(typeof(ExcelWorksheetViewModel), nameof(ValidateHeaders))]
    public ReadOnlyObservableCollection<Header> Headers { get; }


    public ExcelWorksheetViewModel()
    {
        Headers = new ReadOnlyObservableCollection<Header>(_headers);
        
        PropertyChanged += ExcelWorksheetViewModel_PropertyChanged;
    }

    private void ExcelWorksheetViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        ValidateAllProperties();
    }


    public void SetWorksheet(ExcelWorksheet worksheet)
    {
        Name = worksheet.Name;
        IgnoreWorksheet = worksheet.IgnoreWorksheet;
        CompareData = worksheet.CompareData;
        HasSecondaryHeader = worksheet.HasSecondaryHeader;
        ComparerWorksheetName = worksheet.ComparerWorksheetName;

        _headers.Clear();
        OnPropertyChanged(nameof(Headers));
        
        foreach (var header in worksheet.Headers)
        {
            _headers.Add(new Header(
                header.Header,
                header.SecondaryHeader,
                header.RenamedHeader?.Header ?? string.Empty,
                header.RenamedHeader?.SecondaryHeader ?? string.Empty));
            OnPropertyChanged(nameof(Headers));
        }
    }
    
    private string ValidateHeader()
    {
        if (string.IsNullOrWhiteSpace(CurrentHeader))
        {
            return "Header is required";
        }

        if (HasSecondaryHeader)
        {
            if (string.IsNullOrWhiteSpace(CurrentSecondaryHeader))
            {
                return "Secondary Header is required";
            }
        }

        if (string.IsNullOrWhiteSpace(CurrentRenamedHeader)
            && !string.IsNullOrWhiteSpace(CurrentRenamedSecondaryHeader))
        {
            return "'RenamedHeader' cannot be empty if 'RenamedSecondaryHeader' is specified";
        }

        Header header = new(
            CurrentHeader,
            CurrentSecondaryHeader,
            CurrentRenamedHeader,
            CurrentRenamedSecondaryHeader);

        return Headers.Contains(header)
            ? "Header already exists"
            : string.Empty;
    }

    private bool CanExecuteAddHeader() => string.IsNullOrWhiteSpace(ValidateHeader());
    
    [RelayCommand(CanExecute = nameof(CanExecuteAddHeader))]
    private void AddHeader()
    {
        _headers.Add(new Header(
            CurrentHeader,
            CurrentSecondaryHeader,
            CurrentRenamedHeader,
            CurrentRenamedSecondaryHeader));
        OnPropertyChanged(nameof(Headers));
        CurrentHeader = CurrentSecondaryHeader = CurrentRenamedHeader = CurrentRenamedSecondaryHeader = string.Empty;
    }

    [RelayCommand]
    private void RemoveHeader(Header header)
    {
        _headers.Remove(header);
        OnPropertyChanged(nameof(Headers));
    }
    
    public static ValidationResult ValidateHeaders(object? _, ValidationContext context)
    {
        return context.ObjectInstance is ExcelWorksheetViewModel { IgnoreWorksheet: false, CompareData: true, Headers.Count: 0 }
            ? new ValidationResult("No headers found")
            : ValidationResult.Success!;
    }

    public void Dispose()
    {
        PropertyChanged -= ExcelWorksheetViewModel_PropertyChanged;
        _headers.Clear();
    }
}


public record Header(
    string Name,
    string? SecondaryName = null,
    string? RenamedName = null,
    string? RenamedSecondaryName = null)
{
    public override string ToString() => string.IsNullOrWhiteSpace(SecondaryName) ? Name : $"{SecondaryName}.{Name}";
}