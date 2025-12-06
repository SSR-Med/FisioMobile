namespace FisioMobile.Application.Features.Paciente.GetAllPaciente.Queries;

using AutoMapper;
using FisioMobile.Application.Features.Paciente.Dtos;
using FisioMobile.Core.Dtos;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using PacienteEntity = FisioMobile.Core.Entities.Paciente;

public class GetAllPacienteQueryHandler: IRequestHandler<GetAllPacienteQuery, ResponsePaginationDto<PacienteDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllPacienteQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ResponsePaginationDto<PacienteDto>> Handle(GetAllPacienteQuery request, CancellationToken cancellationToken)
    {
        var pacienteData = await _unitOfWork.Repository<PacienteEntity >().GetAllAsync(
            where: p =>
                (string.IsNullOrEmpty(request.Nombre) || p.Nombre.Contains(request.Nombre)) &&
                (string.IsNullOrEmpty(request.TipoDocumento) || p.TipoDocumento == request.TipoDocumento) &&
                (string.IsNullOrEmpty(request.NumeroDocumento) || p.NumeroDocumento == request.NumeroDocumento) &&
                (!request.Id.HasValue || p.Id == request.Id),
            pageNumber: request.Page,
            pageSize: request.PageSize
        );

        var pacienteDtoData = _mapper.Map<IEnumerable<PacienteDto>>(pacienteData.Data);

        return new ResponsePaginationDto<PacienteDto>
        {
            Data = pacienteDtoData,
            HasNext = pacienteData.HasNext,
            HasPrevious = pacienteData.HasPrevious,
            TotalRecords = pacienteData.TotalRecords,
        };
    }
}