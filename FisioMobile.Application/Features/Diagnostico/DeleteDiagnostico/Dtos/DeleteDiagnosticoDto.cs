namespace FisioMobile.Application.Features.Diagnostico.DeleteDiagnostico.Dtos;

public class DeleteDiagnosticoDto
{
    public required int PacienteId { get; set; }
    public required DateTime FechaAlta { get; set; }
}