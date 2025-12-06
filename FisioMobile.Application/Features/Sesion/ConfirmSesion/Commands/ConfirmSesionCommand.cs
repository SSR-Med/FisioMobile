namespace FisioMobile.Application.Features.Sesion.ConfirmSesion.Commands;

using FisioMobile.Application.Features.Sesion.Dtos;
using MediatR;

public class ConfirmSessionCommand: DiagnosticoSesionDto, IRequest<Unit>
{
    public required bool Confirmacion { get; set; }
    public required DateTime FechaInicio { get; set; }
}