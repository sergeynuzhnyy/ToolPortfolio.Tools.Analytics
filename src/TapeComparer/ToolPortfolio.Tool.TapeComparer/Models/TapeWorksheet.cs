namespace ToolPortfolio.Tool.TapeComparer.Models;

public class TapeWorksheet
{
    #region Properties
    
#pragma warning disable  CS8618

    public int LoanNumberIndex { get; set; }
    public string Name { get; set; }
    public List<TapeRow> TapeRows { get; set; }
    
#pragma warning disable  CS8618

    #endregion
}