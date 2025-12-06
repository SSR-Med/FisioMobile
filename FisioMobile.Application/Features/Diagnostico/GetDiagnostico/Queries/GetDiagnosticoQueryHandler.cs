namespace FisioMobile.Application.Features.Diagnostico.GetDiagnostico.Queries;

using AutoMapper;
using FisioMobile.Application.Features.Diagnostico.Dtos;
using FisioMobile.Core.Dtos;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using DiagnosticoEntity = FisioMobile.Core.Entities.Diagnostico;

public class GetDiagnosticoQueryHandler: IRequestHandler<GetDiagnosticoQuery, ResponsePaginationDto<DiagnosticoDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetDiagnosticoQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ResponsePaginationDto<DiagnosticoDto>> Handle(GetDiagnosticoQuery request, CancellationToken cancellationToken)
    {
        var diagnosticos = await _unitOfWork.Repository<DiagnosticoEntity>().GetAllAsync(
            pageNumber: request.Page,
            pageSize: request.PageSize,
            where: x => x.PacienteId == request.PacienteId &&
                         (string.IsNullOrEmpty(request.Patologia) || x.Patalogia.Contains(request.Patologia)) &&
                         (!request.NumeroTerapias.HasValue || x.NumeroTerapias == request.NumeroTerapias) &&
                         (!request.FechaAlta.HasValue || x.FechaAlta.Date == request.FechaAlta.Value.Date) &&
                         (!request.Id.HasValue || x.Id == request.Id.Value)
        );

        return new ResponsePaginationDto<DiagnosticoDto>
        {
            Data = _mapper.Map<IEnumerable<DiagnosticoDto>>(diagnosticos),
            HasNext = diagnosticos.HasNext,
            HasPrevious = diagnosticos.HasPrevious,
            TotalRecords = diagnosticos.TotalRecords
        };
    }
}