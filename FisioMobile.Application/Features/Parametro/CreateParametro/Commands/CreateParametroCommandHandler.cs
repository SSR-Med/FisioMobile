namespace FisioMobile.Application.Features.Parametro.CreateParametro.Commands;

using System.Text.Json;
using FisioMobile.Core.Constant;
using FisioMobile.Core.Exceptions;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using MediatR;
using ParametroEntity = FisioMobile.Core.Entities.Parametro;

public class CreateParametroCommandHandler: IRequestHandler<CreateParametroCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateParametroCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(CreateParametroCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var parametroBuscado = await _unitOfWork.Repository<ParametroEntity>().FirstOrDefaultAsync(where: x => x.Key == request.Key );

            if(parametroBuscado is null)
            {
                throw new NotFoundException(Message.NotFound("Parametro"));
            }

            JsonElement parametros = parametroBuscado.Value;

            IEnumerable<string> parametrosList = JsonSerializer.Deserialize<IEnumerable<string>>(parametros.GetRawText())!;

            if(parametrosList.Contains(request.Parametro))
            {
                throw new ConflictException("El parametro ya existe en la lista");
            }

            parametrosList.Append(request.Parametro.ToUpper().Trim());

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