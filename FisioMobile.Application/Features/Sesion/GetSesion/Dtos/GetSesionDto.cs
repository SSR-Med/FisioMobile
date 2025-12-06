namespace FisioMobile.Application.Features.Sesion.GetSesion.Dtos;

using FisioMobile.Application.Features.Sesion.Dtos;
using FisioMobile.Core.Dtos;

public class GetSesionDto: PaginationDto
{
    public required DiagnosticoSesionDto DiagnosticoSesion { get; set; }
    public DateTime? FechaInicio { get; set; }
    public bool? Confirmacion { get; set; }
}