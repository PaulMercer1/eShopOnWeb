using System.Collections.Generic;
using System.Threading.Tasks;
using Ardalis.Specification;
using Microsoft.eShopWeb.ApplicationCore.Entities;

namespace Microsoft.eShopWeb.ApplicationCore.Interfaces;

public interface IAsyncRepository<T> where T : BaseEntity, IAggregateRoot
{
    public Task<T> GetByIdAsync(int id);
    public Task<IReadOnlyList<T>> ListAllAsync();
    public Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec);
    public Task<T> AddAsync(T entity);
    public Task UpdateAsync(T entity);
    public Task DeleteAsync(T entity);
    public Task<int> CountAsync(ISpecification<T> spec);
    public Task<T> FirstAsync(ISpecification<T> spec);
    public Task<T> FirstOrDefaultAsync(ISpecification<T> spec);
}
