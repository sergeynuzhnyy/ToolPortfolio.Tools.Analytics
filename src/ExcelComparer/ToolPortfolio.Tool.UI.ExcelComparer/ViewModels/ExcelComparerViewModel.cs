using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Validators;
using ToolPortfolio.Tool.ExcelComparer.Common;
using ToolPortfolio.Tool.ExcelComparer.Mappers;
using ToolPortfolio.Tool.ExcelComparer.Models;
using ToolPortfolio.Tool.ExcelComparer.Services;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.UI.ExcelComparer.Validators;
using ToolPortfolio.Tool.UI.ExcelComparer.Views;
using ToolPortfolio.Tool.ViewModels;

namespace ToolPortfolio.Tool.UI.ExcelComparer.ViewModels;

public partial class ExcelComparerViewModel : ToolViewModel<ExcelComparerViewModel>
{
    private readonly Func<ExcelComparerTemplateViewModel> _excelComparerTemplateViewModelFactory;
    private readonly IExcelComparerRepository _repository;


    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator]
    [Display(Name = "First Excel")]
    private ToolFileInfo _excel1ToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\ComparerTape\bucket1\9-9 ASF ADMT 2025-NQM4 1296.xlsx" }
#endif
        ;


    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator]
    [Display(Name = "Second Excel")]
    private ToolFileInfo _excel2ToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\ComparerTape\bucket1\9-11 ASF ADMT 2025-NQM4 1296 2.xlsx" }
#endif
        ;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FolderValidator(allowEmpty: false)]
    [Display(Name = "Folder result")]
    private ToolFolderInfo _resultToolFolder = new()
#if DEBUG
            { FolderPath = @"D:\FILES\DATA\ComparerTape\bucket1\result" }
#endif
        ;

    // Comparer Settings
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    private TemplateComparerEnum _templateComparer = TemplateComparerEnum.Asf;

    [ObservableProperty] private bool _compareOnlyScheme;
    [ObservableProperty] private bool _ignoreCase;
    [ObservableProperty] private bool _ignoreMissingWorksheets;
    [ObservableProperty] private bool _ignoreOrderWorksheets;
    [ObservableProperty] private bool _ignoreMissingColumns;
    [ObservableProperty] private bool _ignoreOrderColumns;
    [ObservableProperty] private bool _ignoreMissingValues = true;
    [ObservableProperty] private bool _ignoreOrderValues = true;

    [ObservableProperty] [ComparerValidator] [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    private ExcelComparerTemplate? _template;

    
    private readonly ObservableCollection<ExcelComparerTemplate> _templates = [];
    public ReadOnlyObservableCollection<ExcelComparerTemplate> Templates { get; }


    [ObservableProperty] private bool _isBusyTemplates = false;

    public ExcelComparerViewModel(
        IExcelComparerRepository repository,
        Func<ExcelComparerTemplateViewModel> excelComparerTemplateViewModelFactory,
        IToolViewModelDeps deps) : base(deps)
    {
        _excelComparerTemplateViewModelFactory = excelComparerTemplateViewModelFactory;
        _repository = repository;

        Templates = new ReadOnlyObservableCollection<ExcelComparerTemplate>(_templates);

        Name = "Excel Comparer";
        GetRequestForTask = (status, progress) => new ExcelComparerRequest
        {
            Tape1ToolFile = Excel1ToolFile.Clone(),
            Tape2ToolFile = Excel2ToolFile.Clone(),
            ResultToolFolder = ResultToolFolder.Clone(),
            Settings = new ExcelComparerSettings
            {
                 TemplateComparer = TemplateComparer,
                 Template = Template,
                 CompareOnlyScheme = CompareOnlyScheme,
                 IgnoreCase = IgnoreCase,
                 IgnoreMissingWorksheets = IgnoreMissingWorksheets,
                 IgnoreOrderWorksheets = IgnoreOrderWorksheets,
                 IgnoreMissingColumns = IgnoreMissingColumns,
                 IgnoreOrderColumns = IgnoreOrderColumns,
                 IgnoreMissingValues = IgnoreMissingValues,
                 IgnoreOrderValues = IgnoreOrderValues
            },
            ProgressStatus = status,
            ProgressIndicator = progress,
        };
        
        ExcludeProperties.Add(nameof(TemplateComparer));
        ExcludeProperties.Add(nameof(Template));

        Task.Run(() => IsBusyTemplates = true)
            .ContinueWith(async _ =>
                (await _repository.GetExcelComparerTemplatesAsync())
                .ToList()
                .ForEach(comparerTemplate =>
                {
                    ExcelComparerTemplate template = comparerTemplate.ToModel();
                    _templates.Add(template);
                })
            ).Unwrap()
            .ContinueWith(_ => IsBusyTemplates = true);
    }


    [RelayCommand]
    private async Task SelectFirstTapeFile()
    {
        Excel1ToolFile.FilePath =
            await SelectFileDialog("Select the First Excel file", "Excel Workbook (*.xlsx)|*.xlsx");
    }


    [RelayCommand]
    private async Task SelectSecondTapeFile()
    {
        Excel2ToolFile.FilePath =
            await SelectFileDialog("Select the Second Excel file", "Excel Workbook (*.xlsx)|*.xlsx");
    }


    [RelayCommand]
    private async Task SelectSaveFolder()
    {
        ResultToolFolder.FolderPath = await SelectFolderDialog("Select a Folder to save result");
    }


    [RelayCommand]
    private async Task AddTemplate()
    {
        using var viewModel = _excelComparerTemplateViewModelFactory();
        var window = new ExcelComparerTemplateView { DataContext = viewModel };

        try
        {
            var template = await DialogService.ShowDialog<object?>(window);

            switch (template)
            {
                case null:
                    return;
                case ExcelComparerTemplate excelComparerTemplate:
                    _templates.Add(excelComparerTemplate);
                    Template = excelComparerTemplate;
                    await _repository.InsertExcelComparerTemplatesAsync([ excelComparerTemplate.ToDto() ]);
                    NotificationService.Send(new InfoMessage($"Added Template: {excelComparerTemplate.Name}"));
                    break;
                default:
                    throw new Exception("Template not found");
            }
        }
        catch (Exception e)
        {
            NotificationService.Send(new ErrorMessage(e));
        }
    }

    private bool CanEditOrDeleteTemplate() => Template is not null;

    [RelayCommand(CanExecute = nameof(CanEditOrDeleteTemplate))]
    private async Task EditTemplate(ExcelComparerTemplate template)
    {
        using var viewModel = _excelComparerTemplateViewModelFactory();
        viewModel.SetTemplate(template);
        var window = new ExcelComparerTemplateView { DataContext = viewModel };

        try
        {
            var result = await DialogService.ShowDialog<object?>(window);

            switch (result)
            {
                case null:
                    return;
                case ExcelComparerTemplate excelComparerTemplate:
                    _templates.Insert(_templates.IndexOf(template), excelComparerTemplate);
                    await _repository.InsertExcelComparerTemplatesAsync([ excelComparerTemplate.ToDto() ]);

                    Template = excelComparerTemplate;

                    _templates.Remove(template);
                    await _repository.RemoveExcelComparerTemplatesAsync([ template.ToDto() ]);

                    NotificationService.Send(new InfoMessage($"Template Name: {excelComparerTemplate.Name}"));
                    break;
                default:
                    throw new Exception("Template not found");
            }
        }
        catch (Exception e)
        {
            NotificationService.Send(new ErrorMessage(e));
        }
    }

    [RelayCommand(CanExecute = nameof(CanEditOrDeleteTemplate))]
    private async Task DeleteTemplate(ExcelComparerTemplate template)
    {
        _templates.Remove(template);
        await _repository.RemoveExcelComparerTemplatesAsync([ template.ToDto() ]);
    }
}