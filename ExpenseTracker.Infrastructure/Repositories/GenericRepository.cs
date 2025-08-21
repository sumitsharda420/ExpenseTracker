using ExpenseTracker.Core.Abstractions;
using ExpenseTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;


namespace ExpenseTracker.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly ExpenseTrackerDbContext _ctx;
    public GenericRepository(ExpenseTrackerDbContext ctx) => _ctx = ctx;

    public async Task<T?> GetByIdAsync(int id) => await _ctx.Set<T>().FindAsync(id);

    public async Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? filter = null)
    {
        IQueryable<T> q = _ctx.Set<T>();
        if (filter != null) q = q.Where(filter);
        return await q.AsNoTracking().ToListAsync();
    }

    public async Task<T> AddAsync(T entity)
    {
        _ctx.Set<T>().Add(entity);
        await _ctx.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _ctx.Set<T>().Update(entity);
        await _ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _ctx.Set<T>().Remove(entity);
        await _ctx.SaveChangesAsync();
    }
}
