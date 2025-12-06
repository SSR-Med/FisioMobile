namespace FisioMobile.Application.Features.Paciente.GetAllPaciente.Queries;

using FisioMobile.Application.Features.Paciente.Dtos;
using FisioMobile.Core.Dtos;
using MediatR;

public class GetAllPacienteQuery : PaginationDto, IRequest<ResponsePaginationDto<PacienteDto>>
{
    public string? Nombre { get; set; }
    public string? TipoDocumento { get; set; }
    public string? NumeroDocumento { get; set; }
    public long? Id { get; set; }
}