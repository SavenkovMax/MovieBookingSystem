using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Interfaces.Repositories;

namespace MovieBookingSystem.Domain.Interfaces;

public interface IUnitOfWork
{
    IRepository<T> GetRepository<T>() where T : EntityBase;
    Task SaveAsync(CancellationToken cancellationToken = default);
}
