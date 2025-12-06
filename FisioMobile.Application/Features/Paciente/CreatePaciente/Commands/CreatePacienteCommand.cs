namespace FisioMobile.Application.Features.Paciente.CreatePaciente.Commands;

using FisioMobile.Application.Features.Paciente.CreatePaciente.Dtos;
using MediatR;

public class CreatePacienteCommand : CreatePacienteDto, IRequest<Unit>
{
}
