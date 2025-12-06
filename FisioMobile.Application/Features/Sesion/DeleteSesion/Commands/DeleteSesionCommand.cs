namespace FisioMobile.Application.Features.Sesion.DeleteSesion.Commands;

using FisioMobile.Application.Features.Sesion.DeleteSesion.Dtos;
using MediatR;

public class DeleteSesionCommand: DeleteSesionDto, IRequest<Unit>;