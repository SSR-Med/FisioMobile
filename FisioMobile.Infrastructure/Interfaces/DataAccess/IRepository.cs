namespace FisioMobile.Infrastructure.Interfaces.DataAccess;

using System.Linq.Expressions;
using FisioMobile.Core.Dtos;

public interface IRepository<T> where T : class
{
    Task<ResponsePaginationDto<T>> GetAllAsync(
        Expression<Func<T, bool>>? where = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);
    
    Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> where,
        CancellationToken cancellationToken = default);
    
    Task InsertAsync(T entity, CancellationToken cancellationToken = default);
    
    Task DeleteAsync(
        Expression<Func<T, bool>> where,
        CancellationToken cancellationToken = default);
}
