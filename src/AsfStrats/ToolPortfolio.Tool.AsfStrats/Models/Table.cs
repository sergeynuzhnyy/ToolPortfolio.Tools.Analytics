namespace ToolPortfolio.Tool.AsfStrats.Models;

internal class Table
{
    public required string Name { get; set; }
    public required string BucketColumnName { get; set; }
    public required List<Bucket> Items { get; set; }
}