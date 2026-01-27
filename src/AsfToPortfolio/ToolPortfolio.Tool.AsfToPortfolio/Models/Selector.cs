namespace ToolPortfolio.Tool.AsfToPortfolio.Models;

internal class Selector
{
    public string ColumnName { get; }
    public bool SortByBalance { get; }
    public AggregationType Aggregation { get; } = AggregationType.None;
    public IDictionary<string, Func<LoanPortfolio, bool>> Predicates { get; }


    internal Selector(string columnName, IDictionary<string, Func<LoanPortfolio, bool>> predicates)
    {
        ColumnName = columnName;
        SortByBalance = true;
        Predicates = predicates;
    }

    internal Selector(string columnName, bool sortByBalance, IDictionary<string, Func<LoanPortfolio, bool>> predicates)
        : this(columnName, predicates)
    {
        SortByBalance = sortByBalance;
    }

    internal Selector(string columnName, bool sortByBalance, AggregationType aggregation, IDictionary<string, Func<LoanPortfolio, bool>> predicates)
        : this(columnName, sortByBalance, predicates)
    {
        Aggregation = aggregation;
    }
}
