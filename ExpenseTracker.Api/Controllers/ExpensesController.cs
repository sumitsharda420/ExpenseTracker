using ExpenseTracker.Api.Contracts;
using ExpenseTracker.Core.Abstractions;
using ExpenseTracker.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly IGenericRepository<Expense> _repo;
    private const int DemoUserId = 1;

    public ExpensesController(IGenericRepository<Expense> repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int? month, [FromQuery] int? year)
    {
        var items = await _repo.ListAsync(e =>
            e.UserId == DemoUserId &&
            (!month.HasValue || e.Date.Month == month) &&
            (!year.HasValue || e.Date.Year == year));
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateExpenseRequest req)
    {
        var entity = new Expense
        {
            UserId = DemoUserId,
            CategoryId = req.CategoryId,
            Amount = req.Amount,
            Date = req.Date,
            Note = req.Note
        };
        await _repo.AddAsync(entity);
        return Ok(entity);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var list = await _repo.ListAsync(e => e.Id == id && e.UserId == DemoUserId);
        var exp = list.FirstOrDefault();
        if (exp is null) return NotFound();
        await _repo.DeleteAsync(exp);
        return NoContent();
    }
}