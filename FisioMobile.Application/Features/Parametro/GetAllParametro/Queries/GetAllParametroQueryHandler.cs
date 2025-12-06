namespace FisioMobile.Application.Features.Parametro.GetAllParametro.Queries;

using FisioMobile.Core.Dtos;
using MediatR;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using ParametroEntity = FisioMobile.Core.Entities.Parametro;

public class GetAllParametroQueryHandler: IRequestHandler<GetAllParametroQuery, ResponsePaginationDto<ParametroEntity>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllParametroQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponsePaginationDto<ParametroEntity>> Handle(GetAllParametroQuery request, CancellationToken cancellationToken)
    {
        request.Parametro = request.Parametro?.ToUpper().Trim();
        return await _unitOfWork.Repository<ParametroEntity>().GetAllAsync(
            where: x => x.Key == request.Key &&
                        (string.IsNullOrEmpty(request.Parametro) ||
                         x.Value.ToString().Contains(request.Parametro)),
            pageNumber: request.Page,
            pageSize: request.PageSize
        );
    }
}