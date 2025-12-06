namespace FisioMobile.Application.Features.Paciente.UpdatePaciente.Commands;

using FisioMobile.Application.Features.Paciente.Dtos;
using MediatR;

public class UpdatePacienteCommand : PacienteDto, IRequest<Unit>
{
    public required long Id { get; set; }
}
