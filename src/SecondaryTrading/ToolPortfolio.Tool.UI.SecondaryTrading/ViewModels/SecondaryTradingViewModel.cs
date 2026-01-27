using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Core.Validators;
using ToolPortfolio.Tool.SecondaryTrading.Common;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.ViewModels;

namespace ToolPortfolio.Tool.UI.SecondaryTrading.ViewModels;

public partial class SecondaryTradingViewModel : ToolViewModel<SecondaryTradingViewModel>
{
    public SecondaryTradingViewModel(IToolViewModelDeps deps) : base(deps)
    {
        Name = "Secondary Trading Report";
        GetRequestForTask = (status, progress) => new SecondaryTradingRequest
        {
            FilesToolFolder = FilesToolFolder.Clone(),
            ResultToolFolder = ResultToolFolder.Clone(),
            ProgressStatus = status,
            ProgressIndicator = progress,
        };
    }


    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FolderValidator(allowEmpty: false)]
    [Display(Name = "Data files folder")]
    private ToolFolderInfo _filesToolFolder = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FolderValidator(allowEmpty: false)]
    [Display(Name = "Folder result")]
    private ToolFolderInfo _resultToolFolder = new();


    [RelayCommand]
    private async Task SelectFilesFolder()
    {
        FilesToolFolder.FolderPath = await SelectFolderDialog("Select a Folder with files \"SummaryWithQuotes\"");
    }

    [RelayCommand]
    private async Task SelectSaveFolder()
    {
        ResultToolFolder.FolderPath = await SelectFolderDialog("Select a Folder to save result");
    }
}