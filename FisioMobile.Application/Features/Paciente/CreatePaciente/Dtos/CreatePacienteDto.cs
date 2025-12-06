namespace FisioMobile.Application.Features.Paciente.CreatePaciente.Dtos;

public class CreatePacienteDto
{
    public required string TipoDocumento { get; set; }
    public required string NumeroDocumento { get; set; }
    public required DateTime FechaNacimiento { get; set; }
    public required string Nombre { get; set; }
}
