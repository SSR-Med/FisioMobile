namespace FisioMobile.Application.Features.Sesion.CreateSesion.Commands;

using AutoMapper;
using FisioMobile.Application.Features.Diagnostico.GetDiagnostico.Queries;
using FisioMobile.Application.Features.Sesion.Dtos;
using FisioMobile.Core.Constant;
using FisioMobile.Core.Exceptions;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using DiagnosticoEntity = FisioMobile.Core.Entities.Diagnostico;

public class CreateSesionCommandHandler: IRequestHandler<CreateSesionCommand, Unit>
{
    private readonly IUnitOfWork _UnitOfWork;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public CreateSesionCommandHandler(IUnitOfWork unitOfWork, IMediator mediator, IMapper mapper)
    {
        _UnitOfWork = unitOfWork;
        _mediator = mediator;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(CreateSesionCommand request, CancellationToken cancellationToken)
    {
        await _UnitOfWork.BeginTransactionAsync();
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
            var sesiones = diagnostico.Sesiones?.ToList() ?? new List<SesionDto>();

            if(sesiones.Any(x => x.FechaInicio.Date == request.FechaInicio.Date))
            {
                throw new ConflictException("Ya existe una sesión para la fecha indicada.");
            }

            sesiones.Add(new SesionDto
            {
                FechaInicio = request.FechaInicio,
                Confirmacion = request.Confirmacion
            });

            diagnostico.Sesiones = sesiones;

            var diagnosticoEntity = _mapper.Map<DiagnosticoEntity>(diagnostico);
            await _UnitOfWork.Repository<DiagnosticoEntity>().InsertAsync(diagnosticoEntity);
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