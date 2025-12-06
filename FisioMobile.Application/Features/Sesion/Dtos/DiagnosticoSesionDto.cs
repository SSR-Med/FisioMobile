namespace FisioMobile.Application.Features.Sesion.Dtos;

using FisioMobile.Core.Dtos;

public class DiagnosticoSesionDto
{
    public required int PacienteId { get; set; }
    public required DateTime FechaAltaDiagnostico { get; set; }
}