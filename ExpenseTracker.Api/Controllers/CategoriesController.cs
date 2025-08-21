using ExpenseTracker.Api.Contracts;
using ExpenseTracker.Core.Abstractions;
using ExpenseTracker.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly IGenericRepository<Category> _repo;

    // NOTE: For demo, we’ll assume userId = 1 (JWT aane ke baad actual userId nikaalenge)
    private const int DemoUserId = 1;

    public CategoriesController(IGenericRepository<Category> repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _repo.ListAsync(c => c.UserId == DemoUserId));

    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryRequest req)
    {
        var cat = new Category { Name = req.Name, UserId = DemoUserId };
        await _repo.AddAsync(cat);
        return Ok(cat);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var list = await _repo.ListAsync(c => c.Id == id && c.UserId == DemoUserId);
        var cat = list.FirstOrDefault();
        if (cat is null) return NotFound();
        await _repo.DeleteAsync(cat);
        return NoContent();
    }
}