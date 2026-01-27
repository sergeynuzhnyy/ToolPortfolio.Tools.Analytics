using System.ComponentModel.DataAnnotations;
using ToolPortfolio.Tool.ExcelComparer.Models;
using ToolPortfolio.Tool.UI.ExcelComparer.ViewModels;

namespace ToolPortfolio.Tool.UI.ExcelComparer.Validators;

public class ComparerValidator : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (validationContext.ObjectInstance is not ExcelComparerViewModel viewModel)
        {
            throw new ArgumentException(
                $"[{nameof(ComparerValidator)}] ObjectInstance must be of type \"{nameof(ExcelComparerViewModel)}\"");
        }

        return viewModel is { TemplateComparer: TemplateComparerEnum.Custom, Template: null } 
            ? new ValidationResult($"'Comparison Template' cannot be null") 
            : ValidationResult.Success;
    }
    
}