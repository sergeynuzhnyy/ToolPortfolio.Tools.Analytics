using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Validators;
using ToolPortfolio.Tool.AsfToPortfolio.Common;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.ViewModels;

namespace ToolPortfolio.Tool.UI.AsfToPortfolio.ViewModels;

public partial class AsfToPortfolioViewModel : ToolViewModel<AsfToPortfolioViewModel>
{
    public AsfToPortfolioViewModel(IToolViewModelDeps deps) : base(deps)
    {
        Name = "Asf to Portfolio";
        GetRequestForTask = (status, progress) => new AsfToPortfolioRequest
        {
            AsfToolFile = AsfToolFile.Clone(),
            IsOriginalLoanAmount = IsOriginalLoanAmount,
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
        
        ExcludeProperties.AddRange(
            nameof(IsOriginalLoanAmount));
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
    [Required(ErrorMessage = "\"Is Orig Balance\" cannot be empty")]
    [Display(Name = "Principal Balance")]
    private bool _isOriginalLoanAmount = true;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FolderValidator(allowEmpty: false)]
    [Display(Name = "Folder result")]
    private ToolFolderInfo _resultToolFolder = new()
#if DEBUG
            { FolderPath = @"D:\FILES\DATA\LEVELS\result" }
#endif
        ;

    
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [Display(Name = "Report Date")]
    private DateTime? _reportDate = null;
    
    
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
    private async Task SelectGeomapFile()
    {
        GeomapToolFile.FilePath = await SelectFileDialog("Select an Geomap json file", "JSON (*.json)|*.json");
    }

    
    [RelayCommand]
    private async Task SelectSaveFolder()
    {
        ResultToolFolder.FolderPath = await SelectFolderDialog("Select a Folder to save result");
    }
}