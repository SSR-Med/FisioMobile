namespace FisioMobile.Application.Features.Diagnostico.CreateDiagnostico.Dtos;

public class CreateDiagnosticoDto
{
    public required int PacienteId { get; set; }
    public required string Patologia { get; set; }
    public required int NumeroTerapias { get; set; }
    public required DateTime FechaAlta { get; set; }
}