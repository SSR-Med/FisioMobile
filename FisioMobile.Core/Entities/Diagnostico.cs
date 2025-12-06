namespace FisioMobile.Core.Entities;

using System.Text.Json;
public class Diagnostico
{
    public long? Id { get; set; }
    public required long PacienteId { get; set; }
    public required string Patalogia { get; set; }
    public required int NumeroTerapias { get; set; }
    public required DateTime FechaAlta { get; set; }
    public required JsonElement Sesion { get; set; }
}