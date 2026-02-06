using System.Text.Json.Serialization;
using ToolPortfolio.Contracts.Models;

namespace ToolPortfolio.Tool.ExcelComparer.Models;

public partial class ExcelComparerTemplate
{
    public static ExcelComparerTemplate Asf => new()
    {
        Name = "ASF",
        Worksheets =
        [
            new ExcelWorksheet
            {
                Name = "ASF",
                ComparerWorksheetName = DataComparer.Equals,
                Headers = [ new ExcelHeader("Loan Number") ]
            },
            new ExcelWorksheet
            {
                Name = "SUP",
                ComparerWorksheetName = DataComparer.Equals,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "BP",
                ComparerWorksheetName = DataComparer.Equals,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
        ]
    };
    
    
    public static ExcelComparerTemplate Maxwell => new()
    {
        Name = "Maxwell",
        Worksheets =
        [
            new ExcelWorksheet
            {
                Name = "Standard Exceptions",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers =
                [
                    new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")),
                    new ExcelHeader("Exception ID")
                ]
            },
            new ExcelWorksheet
            {
                Name = "Grading Report",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Valuation Report",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "ASF Report",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan Number") ]
            },
            new ExcelWorksheet
            {
                Name = "Supplemental Data",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Business Purpose",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                IgnoreWorksheet = true,
                Name = "Data Compare",
                ComparerWorksheetName = DataComparer.StartsWith,
            },
        ]
    };
    
    
    public static ExcelComparerTemplate Mission => new()
    {
        Name = "Mission",
        Worksheets =
        [
            new ExcelWorksheet
            {
                Name = "ASF Report",
                ComparerWorksheetName = DataComparer.Equals,
                Headers = [ new ExcelHeader("Loan Number") ]
            },
            new ExcelWorksheet
            {
                Name = "Supplement Data",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Bus Purp Supp",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Valuation Report",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Rating Agency Grades Summary",
                ComparerWorksheetName = DataComparer.StartsWith,
                HasSecondaryHeader = true,
                Headers = [ new ExcelHeader("Loan ID", "LOAN INFORMATION", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Rating Agency Grades Detail",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers =
                [
                    new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")),
                    new ExcelHeader("Unique Finding ID")
                ]
            },
            new ExcelWorksheet
            {
                Name = "Data Compare Summary",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Field Label") ]
            },
            new ExcelWorksheet
            {
                IgnoreWorksheet = true,
                Name = "Data Compare Detail",
                ComparerWorksheetName = DataComparer.StartsWith,
            },
        ]
    };
    
    
    public static ExcelComparerTemplate Opus => new()
    {
        Name = "Opus",
        Worksheets =
        [
            new ExcelWorksheet
            {
                Name = "ASF Report",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan Number") ]
            },
            new ExcelWorksheet
            {
                Name = "Standard Findings",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Rating Agency Grades Summary",
                ComparerWorksheetName = DataComparer.StartsWith,
                HasSecondaryHeader = true,
                Headers = [ new ExcelHeader("Loan ID", "LOAN INFORMATION", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "ATR OR QM",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Supplemental Data",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Business Purpose Supplement",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Valuation Report",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                IgnoreWorksheet = true,
                Name = "Data Compare ",
                ComparerWorksheetName = DataComparer.StartsWith
            },
            new ExcelWorksheet
            {
                Name = "Standard Findings",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
        ]
    };
    
    
    public static ExcelComparerTemplate Clarifii => new()
    {
        Name = "Clarifii",
        Worksheets =
        [
            new ExcelWorksheet
            {
                Name = "Loan Review SLA Report",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "ASF Report",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan Number") ]
            },
            new ExcelWorksheet
            {
                Name = "Valuation Report",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Supplemental Data",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Rating Agency Grades Summary",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "Rating Agency Grades Detail",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ 
                    new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")),
                    new ExcelHeader("Unique Finding ID"),
                ]
            },
            new ExcelWorksheet
            {
                Name = "MLS Plus Report",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                IgnoreWorksheet = true,
                Name = "Data Compare",
                ComparerWorksheetName = DataComparer.StartsWith
            },
            new ExcelWorksheet
            {
                Name = "Business Purpose Supplement",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
            new ExcelWorksheet
            {
                Name = "ATR OR QM",
                ComparerWorksheetName = DataComparer.StartsWith,
                Headers = [ new ExcelHeader("Loan ID", renamedHeader: new ExcelHeader("Loan Number")) ]
            },
        ]
    };
}