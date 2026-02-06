using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Validators;
using ToolPortfolio.Tool.CombinedTape.Common;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.ViewModels;

namespace ToolPortfolio.Tool.UI.CombinedTape.ViewModels;

public partial class CombinedTapeViewModel : ToolViewModel<CombinedTapeViewModel>
{
    public CombinedTapeViewModel(IToolViewModelDeps deps) : base(deps)
    {
        Name = "Combined Tape";
        GetRequestForTask = (status, progress) => new CombinedTapeRequest
        {
            MaxwellToolFile = MaxwellToolFile.Clone(),
            MissionToolFile = MissionToolFile.Clone(),
            OpusToolFile = OpusToolFile.Clone(),
            ClarifiiToolFile = ClarifiiToolFile.Clone(),
            ResultToolFolder = ResultToolFolder.Clone(),
            FicoToolFile = FicoToolFile.Clone(),
            SecuritizationToolFile = SecuritizationToolFile.Clone(),
            ServicingToolFile = ServicingToolFile.Clone(),
            ProgressStatus = status,
            ProgressIndicator = progress,
        };
    }


    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(Any = true)]
    [Display(Name = "Maxwell report")]
    private ToolFileInfo _maxwellToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\CombinedTape\7-16 Maxwell DD Report.xlsx" }
#endif
        ;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(Any = true)]
    [Display(Name = "Mission report")]
    private ToolFileInfo _missionToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\CombinedTape\7-16 Mission DD Report.xlsx" }
#endif
        ;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(Any = true)]
    [Display(Name = "Opus report")]
    private ToolFileInfo _opusToolFile = new()
#if DEBUG
            // { FilePath = @"D:\FILES\DATA\CombinedTape\7-16 Mission DD Report.xlsx" }
#endif
        ;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(Any = true)]
    [Display(Name = "Clarifii report")]
    private ToolFileInfo _clarifiiToolFile = new()
#if DEBUG
        { FilePath = @"D:\FILES\DATA\CombinedTape\Cake_A&D_120lns_01.21.2026.xlsx" }
#endif
        ;


    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(AllowEmpty = true)]
    [Display(Name = "Loans for Securitization report")]
    private ToolFileInfo _securitizationToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\CombinedTape\7-16 TG - ADMT 2025-NQM3 1285.xlsx" }
#endif
        ;


    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(AllowEmpty = true)]
    [Display(Name = "Servicing report")]
    private ToolFileInfo _servicingToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\CombinedTape\Scheduled Balances Report 2025-07-01.xlsx" }
#endif
        ;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(AllowEmpty = true)]
    [Display(Name = "Updated FICO report")]
    private ToolFileInfo _ficoToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\CombinedTape\Updated FICO 4.xlsx" }
#endif
        ;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FolderValidator(allowEmpty: false)]
    [Display(Name = "Folder result")]
    private ToolFolderInfo _resultToolFolder = new()
#if DEBUG
            { FolderPath = @"D:\FILES\DATA\CombinedTape\result" }
#endif
        ;


    [RelayCommand]
    private async Task SelectMaxwellFile()
    {
        MaxwellToolFile.FilePath =
            await SelectFileDialog("Select the Excel file \"Maxwell report\"", "Excel Workbook (*.xlsx)|*.xlsx");
    }


    [RelayCommand]
    private async Task SelectMissionFile()
    {
        MissionToolFile.FilePath =
            await SelectFileDialog("Select the Excel file \"Mission report\"", "Excel Workbook (*.xlsx)|*.xlsx");
    }


    [RelayCommand]
    private async Task SelectOpusFile()
    {
        OpusToolFile.FilePath =
            await SelectFileDialog("Select the Excel file \"Opus report\"", "Excel Workbook (*.xlsx)|*.xlsx");
    }


    [RelayCommand]
    private async Task SelectClarifiiFile()
    {
        ClarifiiToolFile.FilePath =
            await SelectFileDialog("Select the Excel file \"Clarifii report\"", "Excel Workbook (*.xlsx)|*.xlsx");
    }


    [RelayCommand]
    private async Task SelectSecuritizationFile()
    {
        SecuritizationToolFile.FilePath = await SelectFileDialog("Select the Excel file \"Loans for Securitization report\"",
            "Excel Workbook (*.xlsx)|*.xlsx");
    }


    [RelayCommand]
    private async Task SelectServicingFile()
    {
        ServicingToolFile.FilePath =
            await SelectFileDialog("Select the Excel file  \"Servicing report\"", "Excel Workbook (*.xlsx)|*.xlsx");
    }


    [RelayCommand]
    private async Task SelectFicoFile()
    {
        FicoToolFile.FilePath =
            await SelectFileDialog("Select the Excel file \"Updated FICO report\"", "Excel Workbook (*.xlsx)|*.xlsx");
    }


    [RelayCommand]
    private async Task SelectSaveFolder()
    {
        ResultToolFolder.FolderPath = await SelectFolderDialog("Select a Folder to save result");
    }
}