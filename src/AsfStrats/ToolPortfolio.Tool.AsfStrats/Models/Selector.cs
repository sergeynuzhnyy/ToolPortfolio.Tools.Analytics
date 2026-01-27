namespace ToolPortfolio.Tool.AsfStrats.Models;

internal class Selector
{
    public string Name { get; }
    public string ColumnName { get; }
    public bool SortByBalance { get; }
    public AggregationType Aggregation { get; } = AggregationType.None;
    public IDictionary<string, Func<LoanStrats, bool>> Predicates { get; }


    internal Selector(string name, string columnName, IDictionary<string, Func<LoanStrats, bool>> predicates)
    {
        Name = name;
        ColumnName = columnName;
        SortByBalance = true;
        Predicates = predicates;
    }

    internal Selector(string name, string columnName, bool sortByBalance, IDictionary<string, Func<LoanStrats, bool>> predicates)
        : this(name, columnName, predicates)
    {
        SortByBalance = sortByBalance;
    }

    internal Selector(string name, string columnName, bool sortByBalance, AggregationType aggregation, IDictionary<string, Func<LoanStrats, bool>> predicates)
        : this(name, columnName, sortByBalance, predicates)
    {
        Aggregation = aggregation;
    }
}
