namespace FisioMobile.Application.Features.Diagnostico.DeleteDiagnostico.Commands;

using FisioMobile.Core.Constant;
using FisioMobile.Core.Exceptions;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using DiagnosticoEntity = FisioMobile.Core.Entities.Diagnostico;

public class DeleteDiagnosticoCommandHandler: IRequestHandler<DeleteDiagnosticoCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDiagnosticoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteDiagnosticoCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var diagnosticoBuscado = await _unitOfWork.Repository<DiagnosticoEntity>().FirstOrDefaultAsync(where: x => x.PacienteId == request.PacienteId && x.FechaAlta == request.FechaAlta);
            if(diagnosticoBuscado is null)
            {
                throw new NotFoundException(Message.NotFound("Diagnostico"));
            }
            await _unitOfWork.Repository<DiagnosticoEntity>().DeleteAsync(where: x => x.Id == diagnosticoBuscado.Id);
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