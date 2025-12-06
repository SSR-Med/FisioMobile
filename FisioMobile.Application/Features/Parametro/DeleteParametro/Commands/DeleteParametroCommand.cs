namespace FisioMobile.Application.Features.Parametro.DeleteParametro.Commands;

using FisioMobile.Application.Features.Parametro.Dtos;
using MediatR;

public class DeleteParametroCommand: ParametroDto, IRequest<Unit>;