using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Interfaces;
using MovieBookingSystem.Domain.Interfaces.Repositories;
using MovieBookingSystem.Persistence.Repositories;

namespace MovieBookingSystem.Persistence;

public class UnitOfWork(MovieBookingDbContext context) : IUnitOfWork
{
    private readonly MovieBookingDbContext _context = context;
    private readonly Dictionary<Type, object> _repositories = [];

    public IRepository<T> GetRepository<T>() where T : EntityBase
    {
        if (_repositories.TryGetValue(typeof(T), out var repository))
        {
            return (IRepository<T>)repository;
        }

        var newRepository = new Repository<T>(_context);
        _repositories.Add(typeof(T), newRepository);
        return newRepository;
    }

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
