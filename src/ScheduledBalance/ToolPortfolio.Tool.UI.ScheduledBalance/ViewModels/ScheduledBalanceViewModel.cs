using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Core.Validators;
using ToolPortfolio.Tool.ScheduledBalance.Common;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.ViewModels;

namespace ToolPortfolio.Tool.UI.ScheduledBalance.ViewModels;

public partial class ScheduledBalanceViewModel : ToolViewModel<ScheduledBalanceViewModel>
{
    public ScheduledBalanceViewModel(IToolViewModelDeps deps) : base(deps)
    {
        Name = "Scheduled Balance";
        GetRequestForTask = (status, progress) => new ScheduledBalanceRequest
        {
            Username = Username,
            Password = Password,
            ResultToolFolder = ResultToolFolder.Clone(),
            CutoffDate = CutoffDate,
            ProgressStatus = status,
            ProgressIndicator = progress,
        };
    }
    
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [Required]
    [Display(Name = "Username")]
    private string _username
#if DEBUG
            = "snuzhnyy"
#endif
        ;
    
    
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [Required]
    [Display(Name = "Password")]
    private string _password = string.Empty;

    
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [Display(Name = "Cutoff Date")]
    private DateTime? _cutoffDate = null;

    
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    [FolderValidator(allowEmpty: false)]
    [Display(Name = "Folder result")]
    private ToolFolderInfo _resultToolFolder = new()
#if DEBUG
            { FolderPath = @"D:\FILES\DATA\ScheduledBalance\result" }
#endif
        ;


    [RelayCommand]
    private async Task SelectSaveFolder()
    {
        ResultToolFolder.FolderPath = await SelectFolderDialog("Select a Folder to save result");
    }
}