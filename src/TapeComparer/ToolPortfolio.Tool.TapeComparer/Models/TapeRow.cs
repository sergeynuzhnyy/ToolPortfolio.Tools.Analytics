namespace ToolPortfolio.Tool.TapeComparer.Models;

public class TapeRow
{
    #region Properties
    
#pragma warning disable  CS8618

    public int RowNumber { get; set; }
    public string LoanNumber { get; set; }
    public List<TapeColumn> TapeColumns { get; set; }
    
#pragma warning disable  CS8618

    #endregion
}