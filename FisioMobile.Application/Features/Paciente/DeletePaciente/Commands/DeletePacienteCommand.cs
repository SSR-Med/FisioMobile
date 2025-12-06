namespace FisioMobile.Application.Features.Paciente.DeletePaciente.Commands;

using MediatR;

public class DeletePacienteCommand : IRequest<Unit>
{
    public long Id { get; set; }
}