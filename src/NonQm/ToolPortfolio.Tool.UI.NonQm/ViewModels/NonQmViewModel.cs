using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Core.Validators;
using ToolPortfolio.Tool.NonQm.Common;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.ViewModels;

namespace ToolPortfolio.Tool.UI.NonQm.ViewModels;

public partial class NonQmViewModel : ToolViewModel<NonQmViewModel>
{
    public NonQmViewModel(IToolViewModelDeps deps) : base(deps)
    {
        Name = "NonQM";
        GetRequestForTask = (status, progress) => new NonQmRequest
        {
            LoanStatusToolFile = LoanStatusToolFile.Clone(),
            ResultToolFolder = ResultToolFolder.Clone(),
            GeomapToolFile = GeomapToolFile.Clone(),
            MaxwellToolFile = MaxwellToolFile.Clone(),
            MissionToolFile = MissionToolFile.Clone(),
            OpusToolFile = OpusToolFile.Clone(),
            ClarifiiToolFile = ClarifiiToolFile.Clone(),
            DateReport = ReportDate,
            ProgressStatus = status,
            ProgressIndicator = progress,
        };
    }


    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator]
    [Display(Name = "Loan Status Check")]
    private ToolFileInfo _loanStatusToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\NonQm\TelegramReport_20251209_1545.xlsx" }
#endif
        ;


    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(AllowEmpty = true)]
    [Display(Name = "Maxwell report")]
    private ToolFileInfo _maxwellToolFile = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(AllowEmpty = true)]
    [Display(Name = "Mission report")]
    private ToolFileInfo _missionToolFile = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(AllowEmpty = true)]
    [Display(Name = "Opus report")]
    private ToolFileInfo _opusToolFile = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(AllowEmpty = true)]
    [Display(Name = "Clarifii report")]
    private ToolFileInfo _clarifiiToolFile = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(AllowEmpty = true)]
    [Display(Name = "Geomap data")]
    private ToolFileInfo _geomapToolFile = new();

    
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FolderValidator]
    [Display(Name = "Folder result")]
    private ToolFolderInfo _resultToolFolder = new()
#if DEBUG
        { FolderPath = @"D:\FILES\DATA\NonQm\result" }
#endif
        ;

    
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [Display(Name = "Report Date")]
    private DateTime? _reportDate = null;


    [RelayCommand]
    private async Task SelectLoanStatusFile()
    {
        LoanStatusToolFile.FilePath = await SelectFileDialog("Select the Excel file \"Loan Status Check\"",
            "Excel Workbook (*.xlsx)|*.xlsx");
    }
    
    
    [RelayCommand]
    private async Task SelectMaxwellFile()
    {
        MaxwellToolFile.FilePath = await SelectFileDialog("Select an Maxwell report excel file", "Excel Workbook (*.xlsx)|*.xlsx");
    }

    
    [RelayCommand]
    private async Task SelectMissionFile()
    {
        MissionToolFile.FilePath = await SelectFileDialog("Select an Mission report excel file", "Excel Workbook (*.xlsx)|*.xlsx");
    }

    
    [RelayCommand]
    private async Task SelectOpusFile()
    {
        OpusToolFile.FilePath = await SelectFileDialog("Select an Opus report excel file", "Excel Workbook (*.xlsx)|*.xlsx");
    }


    [RelayCommand]
    private async Task SelectClarifiiFile()
    {
        ClarifiiToolFile.FilePath =
            await SelectFileDialog("Select the Excel file \"Clarifii report\"", "Excel Workbook (*.xlsx)|*.xlsx");
    }


    [RelayCommand]
    private async Task SelectGeomapFile()
    {
        GeomapToolFile.FilePath = await SelectFileDialog("Select the JSON file \"Geomap\"", "JSON (*.json)|*.json");
    }


    [RelayCommand]
    private async Task SelectSaveFolder()
    {
        ResultToolFolder.FolderPath = await SelectFolderDialog("Select a Folder to save result");
    }
}