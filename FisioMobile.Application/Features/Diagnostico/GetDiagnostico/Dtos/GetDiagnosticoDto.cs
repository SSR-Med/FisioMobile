namespace FisioMobile.Application.Features.Diagnostico.GetDiagnostico.Dtos;

using FisioMobile.Core.Dtos;

public class GetDiagnosticoDto: PaginationDto
{
    public int? Id { get; set; }
    public required int PacienteId { get; set; }
    public string? Patologia { get; set; }
    public int? NumeroTerapias { get; set; }
    public DateTime? FechaAlta { get; set; }
}