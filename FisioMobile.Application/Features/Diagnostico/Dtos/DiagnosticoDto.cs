namespace FisioMobile.Application.Features.Diagnostico.Dtos;

using FisioMobile.Application.Features.Sesion.Dtos;

public class DiagnosticoDto
{
    public required int PacienteId { get; set; }
    public required string Patologia { get; set; }
    public required int NumeroTerapias { get; set; }
    public IEnumerable<SesionDto>? Sesiones { get; set; }
    public required DateTime FechaAlta { get; set; }
}