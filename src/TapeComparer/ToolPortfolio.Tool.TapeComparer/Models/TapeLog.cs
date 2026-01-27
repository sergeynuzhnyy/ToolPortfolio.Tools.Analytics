namespace ToolPortfolio.Tool.TapeComparer.Models;

public class TapeLog
{
    #region Properties
    
#pragma warning disable  CS8618

    public List<string> LoanNumbers { get; set; }
    public string SheetName { get; set; }
    public string Column { get; set; }
    public string OldValue { get; set; }
    public string NewValue { get; set; }
    
#pragma warning disable  CS8618

    #endregion
}