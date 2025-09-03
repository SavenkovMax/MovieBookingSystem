using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Interfaces.Repositories;
using System.Linq.Expressions;

namespace MovieBookingSystem.Persistence.Repositories;

public class Repository<T> : IRepository<T> where T : EntityBase
{
    internal readonly MovieBookingDbContext _context;
    internal DbSet<T> _dbSet;

    public Repository(MovieBookingDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbSet
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<T?> GetByIdAsync(
        int id,
        string? includeProperties, 
        bool tracking, 
        CancellationToken cancellationToken)
    {
        if (tracking)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Id == id);
        }

        IQueryable<T> query = _dbSet;
        if (!string.IsNullOrEmpty(includeProperties))
        {
            foreach (var property in includeProperties
                .Split([','], StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(property);
            }
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task CreateAsync(T entity, CancellationToken cancellationToken)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await _dbSet.Where(x => x.Id == id).ExecuteDeleteAsync(cancellationToken);
    }
}
