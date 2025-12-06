namespace FisioMobile.Infrastructure.DataAccess;

using System.Linq.Expressions;
using FisioMobile.Core.Dtos;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using Microsoft.EntityFrameworkCore;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly FisioDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(FisioDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<ResponsePaginationDto<T>> GetAllAsync(
        Expression<Func<T, bool>>? where = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        IQueryable<T> query = _dbSet;

        if (where != null)
        {
            query = query.Where(where);
        }

        var totalRecords = await query.CountAsync(cancellationToken);

        var skip = (pageNumber - 1) * pageSize;
        var data = await query.Skip(skip).Take(pageSize).ToListAsync(cancellationToken);

        return new ResponsePaginationDto<T>
        {
            Data = data,
            HasNext = (pageNumber * pageSize) < totalRecords,
            HasPrevious = pageNumber > 1,
            TotalRecords = totalRecords
        };
    }

    public virtual async Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> where,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(where, cancellationToken);
    }

    public virtual async Task InsertAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public virtual async Task DeleteAsync(
        Expression<Func<T, bool>> where,
        CancellationToken cancellationToken = default)
    {
        var entitiesToDelete = await _dbSet.Where(where).ToListAsync(cancellationToken);
        _dbSet.RemoveRange(entitiesToDelete);
    }
}
