namespace FisioMobile.Application.Features.Parametro.GetAllParametro.Queries;

using FisioMobile.Application.Features.Parametro.GetAllParametro.Dtos;
using FisioMobile.Core.Dtos;
using MediatR;

using ParametroEntity = FisioMobile.Core.Entities.Parametro;

public class GetAllParametroQuery: GetParametroDto, IRequest<ResponsePaginationDto<ParametroEntity>>;