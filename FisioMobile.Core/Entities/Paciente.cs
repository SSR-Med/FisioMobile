namespace FisioMobile.Core.Entities;

public class Paciente
{
    public long Id { get; set; }
    public required string TipoDocumento { get; set; }
    public required string NumeroDocumento { get; set; }
    public required DateTime FechaNacimiento { get; set; }
    public required string Nombre { get; set; }
}