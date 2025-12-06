namespace FisioMobile.Application.Features.Paciente.UpdatePaciente.Commands;

using AutoMapper;
using FisioMobile.Core.Constant;
using FisioMobile.Core.Exceptions;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using PacienteEntity = FisioMobile.Core.Entities.Paciente;

public class UpdatePacienteCommandHandler : IRequestHandler<UpdatePacienteCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdatePacienteCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdatePacienteCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var existingPaciente = await _unitOfWork.Repository<PacienteEntity>().FirstOrDefaultAsync(where: 
                x => x.Id == request.Id
            );    

            if (existingPaciente == null)
            {
                throw new NotFoundException(Message.NotFound("Paciente"));
            }

            var pacienteDocumentoTipo = await _unitOfWork.Repository<PacienteEntity>().FirstOrDefaultAsync(where: 
                x => x.TipoDocumento == request.TipoDocumento && 
                     x.NumeroDocumento == request.NumeroDocumento &&
                     x.Id != request.Id
            );

            if (pacienteDocumentoTipo != null)
            {
                throw new ConflictException("Paciente con el mismo tipo y número de documento ya existe.");
            }

            var paciente = _mapper.Map(request, existingPaciente);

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
