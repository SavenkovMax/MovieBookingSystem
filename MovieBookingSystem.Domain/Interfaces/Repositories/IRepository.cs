using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Models.Sorting;
using System.Linq.Expressions;

namespace MovieBookingSystem.Domain.Interfaces.Repositories;

public interface IRepository<T> where T : EntityBase
{
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T?> GetByIdAsync(
        int id,
        string? includeProperties = null,
        bool tracking = false,
        CancellationToken cancellationToken = default);
    Task CreateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
