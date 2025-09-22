using EShop.Application.Repositories;
using EShop.DataAccessLayer.DbContexts;
using EShop.Domain.Entities.Abstracts;

using Microsoft.EntityFrameworkCore;
namespace EShop.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T :class, IBaseEntity, new()
{
	public readonly EShopDbContext _context;
	public GenericRepository(EShopDbContext context)
	{
		_context = context;
	}
	public async Task AddAsync(T entity)
	{
		await _context.Set<T>().AddAsync(entity);
		await _context.SaveChangesAsync();
	}

	public async Task DeleteAsync(T entity)
	{
		_context.Set<T>().Remove(entity);
		await _context.SaveChangesAsync();

	}

	public async Task<ICollection<T>> GetAllAsync()
	{
		return await _context.Set<T>().ToListAsync();
	}

	public async Task<T> GetByIdAsync(int id)
	{
		return await _context.Set<T>().FindAsync(id);
	}

	public async Task SaveChangeAsync()
	{
		await _context.SaveChangesAsync();
	}

	public Task UpdateAsync(T entity)
	{
		_context.Set<T>().Update(entity);
		return _context.SaveChangesAsync();
	}
}
