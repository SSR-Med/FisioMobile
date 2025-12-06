namespace FisioMobile.Application.Features.Diagnostico.CreateDiagnostico.Commands;

using AutoMapper;
using FisioMobile.Core.Exceptions;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using DiagnosticoEntity = FisioMobile.Core.Entities.Diagnostico;

public class CreateDiagnosticoCommandHandler: IRequestHandler<CreateDiagnosticoCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateDiagnosticoCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(CreateDiagnosticoCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var diagnosticoBuscado = await _unitOfWork.Repository<DiagnosticoEntity>().FirstOrDefaultAsync(where: x => x.FechaAlta == request.FechaAlta && x.PacienteId == request.PacienteId); 
            if (diagnosticoBuscado != null)
            {
                throw new ConflictException("Ya existe un diagnóstico para el paciente en la fecha indicada.");
            }

            var diagnostico = _mapper.Map<DiagnosticoEntity>(request);
            await _unitOfWork.Repository<DiagnosticoEntity>().InsertAsync(diagnostico);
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