using System.Collections;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Markup.Xaml;
using ToolPortfolio.Tool.ExcelComparer.Models;
using ToolPortfolio.Tool.UI.ExcelComparer.ViewModels;

namespace ToolPortfolio.Tool.UI.ExcelComparer.Components;

public partial class ToolWorksheet : UserControl
{
    public static readonly StyledProperty<ExcelWorksheetViewModel> ExcelWorksheetProperty =
        AvaloniaProperty.Register<ToolWorksheet, ExcelWorksheetViewModel>(nameof(ExcelWorksheet));
    public ExcelWorksheetViewModel ExcelWorksheet
    {
        get => GetValue(ExcelWorksheetProperty);
        set => SetValue(ExcelWorksheetProperty, value);
    }
    
    
    public ToolWorksheet()
    {
        InitializeComponent();
    }
}