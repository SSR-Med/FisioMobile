namespace FisioMobile.Application.Features.Sesion.DeleteSesion.Commands;

using System.Text.Json;
using FisioMobile.Application.Features.Sesion.Dtos;
using FisioMobile.Core.Constant;
using FisioMobile.Core.Exceptions;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using DiagnosticoEntity = FisioMobile.Core.Entities.Diagnostico;

public class DeleteSesionCommandHandler: IRequestHandler<DeleteSesionCommand, Unit>
{
    private readonly IUnitOfWork _UnitOfWork;

    public DeleteSesionCommandHandler(IUnitOfWork unitOfWork)
    {
        _UnitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteSesionCommand request, CancellationToken cancellationToken)
    {
        await _UnitOfWork.BeginTransactionAsync();
        try
        {
            var diagnostico = await _UnitOfWork.Repository<DiagnosticoEntity>()
                .FirstOrDefaultAsync(d => d.PacienteId == request.PacienteId && d.FechaAlta == request.FechaAltaDiagnostico);

            if (diagnostico == null)
            {
                throw new NotFoundException(Message.NotFound("Diagnostico"));
            }

            var sesiones = JsonSerializer.Deserialize<IEnumerable<SesionDto>>(diagnostico.Sesion.GetRawText());

            var sesionesUpdated = sesiones!
                .Where(s => s.FechaInicio.Date != request.FechaInicio.Date)
                .ToList();

            diagnostico.Sesion = JsonDocument.Parse(JsonSerializer.Serialize(sesionesUpdated)).RootElement;

            await _UnitOfWork.Repository<DiagnosticoEntity>().InsertAsync(diagnostico);
            await _UnitOfWork.CommitTransactionAsync();

            return Unit.Value;
        }
        catch
        {
            await _UnitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}