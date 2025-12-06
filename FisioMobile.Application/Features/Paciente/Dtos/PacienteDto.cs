namespace FisioMobile.Application.Features.Paciente.Dtos;

public class PacienteDto
{
    public required string TipoDocumento { get; set; }
    public required string NumeroDocumento { get; set; }
    public required DateTime FechaNacimiento { get; set; }
    public required string Nombre { get; set; }
    public IEnumerable<DiagnosticoDto>? Diagnosticos { get; set; }
}