namespace FisioMobile.Application.Features.Parametro.GetAllParametro.Dtos;

using FisioMobile.Core.Dtos;

public class GetParametroDto: PaginationDto
{
    public required string Key { get; set; }
    public string? Parametro { get; set; }
}