namespace FisioMobile.Application.Features.Sesion.GetSesion.Queries;

using FisioMobile.Application.Features.Sesion.GetSesion.Dtos;
using MediatR;
using FisioMobile.Core.Dtos;
using FisioMobile.Application.Features.Sesion.Dtos;

public class GetSesionQuery: GetSesionDto, IRequest<ResponsePaginationDto<SesionDto>>;