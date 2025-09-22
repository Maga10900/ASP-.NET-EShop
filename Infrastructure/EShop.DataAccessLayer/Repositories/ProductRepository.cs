using EShop.Application.Repositories;
using EShop.DataAccessLayer.DbContexts;
using EShop.Domain.Entities.Concretes;
using EShop.Infrastructure.Repositories;
namespace EShop.DataAccessLayer.Repositories;

public class ProductRepository:GenericRepository<Product>, IProductRepository
{
	public ProductRepository(EShopDbContext context) : base(context)
	{
	}



}
