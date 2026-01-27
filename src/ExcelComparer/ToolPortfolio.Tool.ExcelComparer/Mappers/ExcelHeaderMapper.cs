using ToolPortfolio.Tool.Contracts.ExcelComparer.Dto;
using ToolPortfolio.Tool.ExcelComparer.Models;

namespace ToolPortfolio.Tool.ExcelComparer.Mappers;

public static class ExcelHeaderMapper
{
    public static ExcelHeaderDto ToDto(this ExcelHeader model)
    {
        ExcelHeaderDto dto = new()
        {
            Header = model.Header,
            SecondaryHeader = model.SecondaryHeader,
            RenamedHeader = model.RenamedHeader?.ToDto()
        };
        
        return dto;
    }
    
    public static ExcelHeader ToModel(this ExcelHeaderDto dto)
    {
        ExcelHeader model = new()
        {
            Header = dto.Header,
            SecondaryHeader = dto.SecondaryHeader,
            RenamedHeader = dto.RenamedHeader?.ToModel()
        };
        
        return model;
    }
}