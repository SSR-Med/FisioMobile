namespace FisioMobile.Application.Features.Parametro.CreateParametro.Commands;

using FisioMobile.Application.Features.Parametro.Dtos;
using MediatR;

public class CreateParametroCommand: ParametroDto, IRequest<Unit>;