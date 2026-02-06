using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Models.SerialQueue;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Core.Validators;
using ToolPortfolio.Tool.Levels.Common;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.ViewModels;

namespace ToolPortfolio.Tool.UI.Levels.ViewModels;

public partial class LevelsViewModel : ToolViewModel<LevelsViewModel>
{
    public LevelsViewModel(IToolViewModelDeps deps)
        : base(deps)
    {
        Name = "Levels Report";
        GetRequestForTask = (status, progress) => new LevelsRequest
        {
            AsfToolFile = AsfToolFile.Clone(),
            MaxwellToolFile = MaxwellToolFile.Clone(),
            MissionToolFile = MissionToolFile.Clone(),
            OpusToolFile = OpusToolFile.Clone(),
            ClarifiiToolFile = ClarifiiToolFile.Clone(),
            ResultToolFolder = ResultToolFolder.Clone(),
            ProgressStatus = status,
            ProgressIndicator = progress,
        };
    }
    

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator]
    [Display(Name = "ASF tape")]
    private ToolFileInfo _asfToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\LEVELS\4-28 ADMT 2025-NQM2 ASF 1136 1.xlsx" }
#endif
        ;
    
    [ObservableProperty]  
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(Any = true)]
    [Display(Name = "Maxwell report")]
    private ToolFileInfo _maxwellToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\LEVELS\4-25 Maxwell DD Report.xlsx" }
#endif
        ;
    
    [ObservableProperty]  
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(Any = true)]
    [Display(Name = "Mission report")]
    private ToolFileInfo _missionToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\LEVELS\4-28 Mission DD Report.xlsx" }
#endif
        ;
    
    [ObservableProperty]  
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(Any = true)]
    [Display(Name = "Opus report")]
    private ToolFileInfo _opusToolFile = new()
#if DEBUG
            // { FilePath = @"D:\FILES\DATA\LEVELS\4-28 Mission DD Report.xlsx" }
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
    [FolderValidator]
    [Display(Name = "Folder result")]
    private ToolFolderInfo _resultToolFolder = new()
#if DEBUG
            { FolderPath = @"D:\FILES\DATA\LEVELS\result" }
#endif
        ;
    
    
    [RelayCommand]
    private async Task SelectAsfFile()
    {
        AsfToolFile.FilePath = await SelectFileDialog("Select an ASF tape excel file", "Excel Workbook (*.xlsx)|*.xlsx");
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
    private async Task SelectSaveFolder()
    {
        ResultToolFolder.FolderPath = await SelectFolderDialog("Select a Folder to save result");
    }
}