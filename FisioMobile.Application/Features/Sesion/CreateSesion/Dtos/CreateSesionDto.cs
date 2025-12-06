namespace FisioMobile.Application.Features.Sesion.CreateSesion.Dtos;

using FisioMobile.Application.Features.Sesion.Dtos;

public class CreateSesionDto: DiagnosticoSesionDto
{
    public required DateTime FechaInicio { get; set; }
    public bool? Confirmacion { get; set; }
}