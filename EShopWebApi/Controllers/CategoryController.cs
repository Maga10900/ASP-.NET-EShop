using EShop.Application.Repositories;
using EShop.Domain.Entities.Concretes;

using Microsoft.AspNetCore.Mvc;

namespace EShopWebApi.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class CategoryController : ControllerBase
{
	public readonly ICategoryRepository _catrgoryRepository;
	public CategoryController(ICategoryRepository catrgoryRepository)
	{
		_catrgoryRepository = catrgoryRepository;
	}

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var categories = await _catrgoryRepository.GetAllAsync();
		return Ok(categories);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetById(int id)
	{
		var category = await _catrgoryRepository.GetByIdAsync(id);
		if (category == null)
		{
			return NotFound();
		}
		return Ok(category);
	}
	[HttpPost]
	public async Task<IActionResult> Create([FromBody] Category category)
	{
		if (category == null)
		{
			return BadRequest();
		}
		await _catrgoryRepository.AddAsync(category);
		return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
	}
	[HttpPut("{id}")]
	public async Task<IActionResult> Update(int id, [FromBody] Category category)
	{
		if (category == null || category.Id != id)
		{
			return BadRequest();
		}
		var existingCategory = await _catrgoryRepository.GetByIdAsync(id);
		if (existingCategory == null)
		{
			return NotFound();
		}
		existingCategory.Name = category.Name;
		await _catrgoryRepository.UpdateAsync(existingCategory);
		return NoContent();
	}
	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete(int id)
	{
		var category = await _catrgoryRepository.GetByIdAsync(id);
		if (category == null)
		{
			return NotFound();
		}
		await _catrgoryRepository.DeleteAsync(category);
		return NoContent();
	}

}
