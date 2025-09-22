using EShop.Domain.Entities.Abstracts;
namespace EShop.Application.Repositories;

public interface IGenericRepository<T> where T : IBaseEntity, new()
{
	Task<T> GetByIdAsync(int id);
	Task<ICollection<T>> GetAllAsync();
	Task AddAsync(T entity);
	Task UpdateAsync(T entity);
	Task DeleteAsync(T entity);
	Task SaveChangeAsync();
}
