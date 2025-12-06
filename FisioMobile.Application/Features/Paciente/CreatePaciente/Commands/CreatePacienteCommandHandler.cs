namespace FisioMobile.Application.Features.Paciente.CreatePaciente.Commands;

using AutoMapper;
using FisioMobile.Core.Exceptions;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using PacienteEntity = FisioMobile.Core.Entities.Paciente;

public class CreatePacienteCommandHandler : IRequestHandler<CreatePacienteCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreatePacienteCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(CreatePacienteCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var pacienteExists = await _unitOfWork.Repository<PacienteEntity>()
                .FirstOrDefaultAsync(where: p => p.NumeroDocumento == request.NumeroDocumento && p.TipoDocumento == request.TipoDocumento);

            if (pacienteExists != null)
            {
                throw new ConflictException("Ya existe un paciente con el mismo tipo y número de documento.");
            }

            var paciente = _mapper.Map<PacienteEntity>(request);

            await _unitOfWork.Repository<PacienteEntity>().InsertAsync(paciente);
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
