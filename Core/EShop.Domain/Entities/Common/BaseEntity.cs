using EShop.Domain.Entities.Abstracts;
namespace EShop.Domain.Entities.Common;

public class BaseEntity:IBaseEntity
{
	public int Id{ get; set; }

	public DateTime CreateTime{ get; set; } = DateTime.Now;
	public DateTime? UpdateTime{ get; set; }
}
