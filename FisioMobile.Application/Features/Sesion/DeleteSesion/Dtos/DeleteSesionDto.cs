namespace FisioMobile.Application.Features.Sesion.DeleteSesion.Dtos;

using FisioMobile.Application.Features.Sesion.Dtos;

public class DeleteSesionDto: DiagnosticoSesionDto
{
    public required DateTime FechaInicio { get; set; }
}