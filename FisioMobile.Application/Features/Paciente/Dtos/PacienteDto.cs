namespace FisioMobile.Application.Features.Paciente.Dtos;

using FisioMobile.Application.Features.Diagnostico.Dtos;

public class PacienteDto
{
    public long Id { get; set; }
    public required string TipoDocumento { get; set; }
    public required string NumeroDocumento { get; set; }
    public required DateTime FechaNacimiento { get; set; }
    public required string Nombre { get; set; }
    public IEnumerable<DiagnosticoDto>? Diagnosticos { get; set; }
}