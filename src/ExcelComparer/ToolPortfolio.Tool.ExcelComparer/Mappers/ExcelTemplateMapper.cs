using ToolPortfolio.Tool.Contracts.ExcelComparer.Dto;
using ToolPortfolio.Tool.ExcelComparer.Models;

namespace ToolPortfolio.Tool.ExcelComparer.Mappers;

public static class ExcelTemplateMapper
{
    public static ExcelComparerTemplateDto ToDto(this ExcelComparerTemplate model)
    {
        ExcelComparerTemplateDto dto = new()
        {
            Id = model.Id,
            Name = model.Name,
            Worksheets = model.Worksheets.Select(worksheet => worksheet.ToDto()).ToList(),
        };

        return dto;
    }

    public static ExcelComparerTemplate ToModel(this ExcelComparerTemplateDto dto)
    {
        ExcelComparerTemplate model = new()
        {
            Id = dto.Id,
            Name = dto.Name,
            Worksheets = dto.Worksheets.Select(worksheet => worksheet.ToModel()).ToList(),
        };

        return model;
    }
}