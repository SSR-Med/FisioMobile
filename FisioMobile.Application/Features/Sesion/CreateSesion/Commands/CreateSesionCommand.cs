namespace FisioMobile.Application.Features.Sesion.CreateSesion.Commands;

using FisioMobile.Application.Features.Sesion.CreateSesion.Dtos;
using MediatR;

public class CreateSesionCommand: CreateSesionDto, IRequest<Unit>;