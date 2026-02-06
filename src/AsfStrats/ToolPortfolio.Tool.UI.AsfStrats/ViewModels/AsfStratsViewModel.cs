using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Core.Validators;
using ToolPortfolio.Tool.AsfStrats;
using ToolPortfolio.Tool.AsfStrats.Common;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.ViewModels;

namespace ToolPortfolio.Tool.UI.AsfStrats.ViewModels;

public partial class AsfStratsViewModel : ToolViewModel<AsfStratsViewModel>
{
    public AsfStratsViewModel(IToolViewModelDeps deps) : base(deps)
    {
        Name = "Stratifications Report";
        GetRequestForTask = (status, progress) => new AsfStratsRequest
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
            { FilePath = @"D:\FILES\DATA\ASF_Strats\ADMT 2025-NQM2 ASF.xlsx" }
#endif
        ;
    
    [ObservableProperty]  
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(Any = true)]
    [Display(Name = "Maxwell report")]
    private ToolFileInfo _maxwellToolFile = new() 
#if DEBUG
            { FilePath = @"D:\FILES\DATA\ASF_Strats\ADMT 2025-NQM2 Maxwell DD Report.xlsx" }
#endif
        ;
    
    [ObservableProperty]  
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(Any = true)]
    [Display(Name = "Mission report")]
    private ToolFileInfo _missionToolFile = new()
#if DEBUG 
            { FilePath = @"D:\FILES\DATA\ASF_Strats\ADMT 2025-NQM2 Mission DD Report.xlsx" }
#endif
        ;
    
    [ObservableProperty]  
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator(Any = true)]
    [Display(Name = "Opus report")]
    private ToolFileInfo _opusToolFile = new()
#if DEBUG 
            // { FilePath = @"D:\FILES\DATA\ASF_Strats\A&D Securitization Cumulative Report 12.2.2025.xlsx" }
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
    [FolderValidator(allowEmpty: false)]
    [Display(Name = "Folder result")]
    private ToolFolderInfo _resultToolFolder = new()
#if DEBUG
            { FolderPath = @"D:\FILES\DATA\ASF_Strats\result" }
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