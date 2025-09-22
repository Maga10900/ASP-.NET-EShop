using EShop.Application.Repositories;
using EShop.DataAccessLayer.DbContexts;
using EShop.Domain.Entities.Concretes;
using EShop.Infrastructure.Repositories;
namespace EShop.DataAccessLayer.Repositories;

public class CategoryRepository:GenericRepository<Category>, ICategoryRepository
{
	public CategoryRepository(EShopDbContext context) : base(context)
	{
	}
}
