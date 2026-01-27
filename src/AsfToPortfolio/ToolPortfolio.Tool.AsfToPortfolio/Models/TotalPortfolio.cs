using ToolPortfolio.Contracts.Attributes;
using ToolPortfolio.Contracts.Models.Styles;

namespace ToolPortfolio.Tool.AsfToPortfolio.Models;

[MainStyle(HorizontalAlignment = HorizontalAlignment.Center, Font = "Segoe UI", FontSize = 10)]
[HeaderStyle(Background = "#0d6abf", Foreground = "white", FontStyle = FontStyle.Bold)]
[ValueStyle]
public class TotalPortfolio
{
    [ToolField(Order = 1)]
    [ValueStyle(HorizontalAlignment = HorizontalAlignment.Left)]
    public string Name { get; set; } = "Total";
    
    [ToolField(Header = "Total UPB", Order = 2)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal TotalUnpaidBalance { get; set; }
    
    [ToolField(Header = "Count", Order = 3)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0")]
    public decimal Count { get; set; }
    
    [ToolField(Header = "Av Balance", Order = 4)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal AvBalance { get; set; }
    
    [ToolField(Header = "WA FICO", Order = 5)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0")]
    public decimal WaFico { get; set; }
    
    [ToolField(Header = "WA DTI", Order = 6)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal WaDti { get; set; }
    
    [ToolField(Header = "WA LTV", Order = 7)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal WaLtv { get; set; }
    
    [ToolField(Header = "WA CLTV", Order = 8)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal WaCltv { get; set; }
    
    [ToolField(Header = "GWAC", Order = 9)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal Gwac { get; set; }
    
    [ToolField(Header = "GWAC 1st Lien", Order = 10)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal GwacFirstLien { get; set; }
    
    [ToolField(Header = "WALA", Order = 11)]
    [DataOutputFormat(Format = "#,##0")]
    public decimal Wala { get; set; }
}