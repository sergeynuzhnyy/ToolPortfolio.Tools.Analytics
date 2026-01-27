using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Core.Validators;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.TapeComparer.Common;
using ToolPortfolio.Tool.ViewModels;

namespace ToolPortfolio.Tool.UI.TapeComparer.ViewModels;

public partial class TapeComparerViewModel : ToolViewModel<TapeComparerViewModel>
{
    [ObservableProperty]  
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator]
    [Display(Name = "First Tape")]
    private ToolFileInfo _tape1ToolFile = new()
#if DEBUG
            { FilePath = @"D:\FILES\DATA\ComparerTape\bucket1\9-9 ASF ADMT 2025-NQM4 1296.xlsx" }
#endif
        ;
    
    [ObservableProperty]  
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FileValidator]
    [Display(Name = "Second Tape")]
    private ToolFileInfo _tape2ToolFile = new()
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
    
    
    public TapeComparerViewModel(IToolViewModelDeps deps) : base(deps)
    {
        Name = "Tape Comparer (old)";
        GetRequestForTask = (status, progress) =>
            new TapeComparerRequest
            {
                Tape1ToolFile = Tape1ToolFile.Clone(),
                Tape2ToolFile = Tape2ToolFile.Clone(),
                ResultToolFolder = ResultToolFolder.Clone(),
                ProgressStatus = status,
                ProgressIndicator = progress,
            };
    }
    
    
    [RelayCommand]
    private async Task SelectFirstTapeFile()
    {
        Tape1ToolFile.FilePath = await SelectFileDialog("Select the First Excel file", "Excel Workbook (*.xlsx)|*.xlsx");
    }

    
    [RelayCommand]
    private async Task SelectSecondTapeFile()
    {
        Tape2ToolFile.FilePath = await SelectFileDialog("Select the Second Excel file", "Excel Workbook (*.xlsx)|*.xlsx");
    }

    
    [RelayCommand]
    private async Task SelectSaveFolder()
    {
        ResultToolFolder.FolderPath = await SelectFolderDialog("Select a Folder to save result");
    }
}