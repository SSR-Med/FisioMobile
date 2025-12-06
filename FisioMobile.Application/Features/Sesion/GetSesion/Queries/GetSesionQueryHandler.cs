namespace FisioMobile.Application.Features.Sesion.GetSesion.Queries;

using AutoMapper;
using FisioMobile.Application.Features.Diagnostico.GetDiagnostico.Queries;
using FisioMobile.Application.Features.Sesion.Dtos;
using FisioMobile.Core.Dtos;
using MediatR;

public class GetSesionQueryHandler: IRequestHandler<GetSesionQuery, ResponsePaginationDto<SesionDto>>
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public GetSesionQueryHandler(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    public async Task<ResponsePaginationDto<SesionDto>> Handle(GetSesionQuery request, CancellationToken cancellationToken)
    {
        var diagnosticos = await _mediator.Send(new GetDiagnosticoQuery
        {
            PacienteId = request.DiagnosticoSesion.PacienteId,
            FechaAlta = request.DiagnosticoSesion.FechaAltaDiagnostico,
            Page = 1,
            PageSize = int.MaxValue
        }, cancellationToken);

        if(diagnosticos.TotalRecords == 0)
        {
            return new ResponsePaginationDto<SesionDto>
            {
                Data = Array.Empty<SesionDto>(),
                HasNext = false,
                HasPrevious = false,
                TotalRecords = 0
            };
        }

        var sesiones = diagnosticos.Data
            .SelectMany(x => x.Sesiones!)
            .Where(s => (!request.FechaInicio.HasValue || s.FechaInicio.Date == request.FechaInicio.Value.Date) &&
                        (!request.Confirmacion.HasValue || s.Confirmacion == request.Confirmacion))
            .ToList();

        var totalRecords = sesiones.Count;
        var paginatedSesiones = sesiones
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new ResponsePaginationDto<SesionDto>
        {
            Data = paginatedSesiones,
            HasNext = (request.Page * request.PageSize) < totalRecords,
            HasPrevious = request.Page > 1,
            TotalRecords = totalRecords
        };
    }

}