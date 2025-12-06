namespace FisioMobile.Application.Features.Sesion.ConfirmSesion.Commands;

using AutoMapper;
using FisioMobile.Application.Features.Diagnostico.GetDiagnostico.Queries;
using FisioMobile.Application.Features.Sesion.CreateSesion.Commands;
using FisioMobile.Core.Constant;
using FisioMobile.Core.Exceptions;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using DiagnosticoEntity = FisioMobile.Core.Entities.Diagnostico;

public class CreateSesionCommandHandler: IRequestHandler<CreateSesionCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public CreateSesionCommandHandler(IUnitOfWork unitOfWork, IMediator mediator, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mediator = mediator;
        _mapper = mapper;
    }


    public async Task<Unit> Handle(CreateSesionCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var diagnosticos = await _mediator.Send(new GetDiagnosticoQuery
            {
                PacienteId = request.PacienteId,
                FechaAlta = request.FechaAltaDiagnostico,
                Page = 1,
                PageSize = int.MaxValue
            }, cancellationToken);

            if(diagnosticos.TotalRecords == 0)
            {
                throw new NotFoundException(Message.NotFound("Diagnostico"));
            }

            var diagnostico = diagnosticos.Data.First();

            var sesiones = diagnostico.Sesiones!.Where(x => x.FechaInicio.Date == request.FechaInicio);

            if(sesiones.Count() == 0)
            {
                throw new NotFoundException(Message.NotFound("Sesion"));
            }

            var sesionToConfirm = sesiones.First();
            sesionToConfirm.Confirmacion = request.Confirmacion;

            diagnostico.Sesiones = diagnostico.Sesiones!
                .Where(x => x.FechaInicio.Date != request.FechaInicio)
                .Append(sesionToConfirm)
                .ToList();

            var diagnosticoEntity = _mapper.Map<DiagnosticoEntity>(diagnostico);

            await _unitOfWork.Repository<DiagnosticoEntity>().InsertAsync(diagnosticoEntity);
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