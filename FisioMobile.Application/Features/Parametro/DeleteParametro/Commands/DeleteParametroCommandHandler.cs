namespace FisioMobile.Application.Features.Parametro.DeleteParametro.Commands;

using System.Text.Json;
using FisioMobile.Core.Constant;
using FisioMobile.Core.Exceptions;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using ParametroEntity = FisioMobile.Core.Entities.Parametro;

public class DeleteParametroCommandHandler: IRequestHandler<DeleteParametroCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteParametroCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteParametroCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            request.Parametro = request.Parametro.ToUpper().Trim();
            var parametroBuscado = await _unitOfWork.Repository<ParametroEntity>().FirstOrDefaultAsync(where: x => x.Key == request.Key);
            if(parametroBuscado is null)
            {
                throw new NotFoundException(Message.NotFound("Parametro"));
            }

            JsonElement parametros = parametroBuscado.Value;

            IEnumerable<string> parametrosList = JsonSerializer.Deserialize<IEnumerable<string>>(parametros.GetRawText())!;

            if(!parametrosList.Contains(request.Parametro))
            {
                throw new NotFoundException(Message.NotFound("Parametro"));
            }

            parametrosList = parametrosList.Where(x => x != request.Parametro);
            parametroBuscado.Value = JsonSerializer.SerializeToElement(parametrosList);

            await _unitOfWork.Repository<ParametroEntity>().InsertAsync(parametroBuscado);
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