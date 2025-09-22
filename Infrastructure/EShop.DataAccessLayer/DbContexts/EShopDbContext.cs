using EShop.Domain.Entities.Concretes;
using Microsoft.EntityFrameworkCore;
namespace EShop.DataAccessLayer.DbContexts;

public class EShopDbContext:DbContext
{
	public EShopDbContext(DbContextOptions<EShopDbContext> options):base(options)
	{
		
	}
	
	public DbSet<Product> Products { get; set; }
	public DbSet<Category> Categories { get; set; }



}
