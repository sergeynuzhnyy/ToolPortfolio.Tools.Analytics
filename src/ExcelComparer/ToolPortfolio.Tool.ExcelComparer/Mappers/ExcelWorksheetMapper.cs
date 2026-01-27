using ToolPortfolio.Tool.Contracts.ExcelComparer.Dto;
using ToolPortfolio.Tool.ExcelComparer.Models;

namespace ToolPortfolio.Tool.ExcelComparer.Mappers;

public static class ExcelWorksheetMapper
{
    public static ExcelWorksheetDto ToDto(this ExcelWorksheet model)
    {
        ExcelWorksheetDto dto = new()
        {
            Name = model.Name,
            IgnoreWorksheet = model.IgnoreWorksheet,
            CompareData = model.CompareData,
            HasSecondaryHeader = model.HasSecondaryHeader,
            Headers = model.Headers.Select(header => header.ToDto()).ToList(),
        };
        
        return dto;
    }
    
    public static ExcelWorksheet ToModel(this ExcelWorksheetDto dto)
    {
        ExcelWorksheet model = new()
        {
            Name = dto.Name,
            IgnoreWorksheet = dto.IgnoreWorksheet,
            CompareData = dto.CompareData,
            HasSecondaryHeader = dto.HasSecondaryHeader,
            Headers = dto.Headers.Select(header => header.ToModel()).ToList(),
        };
        
        return model;
    }
}