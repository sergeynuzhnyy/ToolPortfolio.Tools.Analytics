namespace ToolPortfolio.Tool.AsfToPortfolio.Models;

internal class Table
{
    public required string BucketColumnName { get; set; }
    public required List<Bucket> Items { get; set; }
}