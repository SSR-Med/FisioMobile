namespace FisioMobile.Application.Features.Paciente.DeletePaciente.Commands;

using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using PacienteEntity = FisioMobile.Core.Entities.Paciente;

public class DeletePacienteCommandHandler: IRequestHandler<DeletePacienteCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeletePacienteCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeletePacienteCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _unitOfWork.Repository<PacienteEntity>().DeleteAsync(where: x => x.Id == request.Id);
            await _unitOfWork.CommitTransactionAsync();
            return Unit.Value;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}