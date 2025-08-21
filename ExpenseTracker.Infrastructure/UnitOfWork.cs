using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExpenseTracker.Core.Abstractions;
using ExpenseTracker.Infrastructure.Persistence;

namespace ExpenseTracker.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly ExpenseTrackerDbContext _ctx;
    public UnitOfWork(ExpenseTrackerDbContext ctx) => _ctx = ctx;
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _ctx.SaveChangesAsync(ct);
    public ValueTask DisposeAsync() => _ctx.DisposeAsync();
}