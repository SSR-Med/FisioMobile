namespace FisioMobile.Application.Features.Diagnostico.GetDiagnostico.Queries;

using FisioMobile.Application.Features.Diagnostico.Dtos;
using FisioMobile.Application.Features.Diagnostico.GetDiagnostico.Dtos;
using FisioMobile.Core.Dtos;
using MediatR;

public class GetDiagnosticoQuery: GetDiagnosticoDto, IRequest<ResponsePaginationDto<DiagnosticoDto>>;