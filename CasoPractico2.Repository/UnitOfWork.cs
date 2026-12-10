using CasoPractico2.Library.Interfaces;
using CasoPractico2.Repository.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace CasoPractico2.Repository;

public class UnitOfWork : IUnitOfWork
{
    private readonly ProductDbContext _context;
    public UnitOfWork(ProductDbContext context) => _context = context;

    public async Task<ITransactionScope> BeginTransactionAsync(CancellationToken ct = default)
    {
        // Si el worker ya abrió una transacción, nos unimos a ella.
        if (_context.Database.CurrentTransaction != null)
            return new JoinedScope();

        var tx = await _context.Database.BeginTransactionAsync(ct);
        return new OwnedScope(tx);
    }

    private sealed class OwnedScope : ITransactionScope
    {
        private readonly IDbContextTransaction _tx;
        public OwnedScope(IDbContextTransaction tx) => _tx = tx;
        public Task CommitAsync(CancellationToken ct = default) => _tx.CommitAsync(ct);
        public ValueTask DisposeAsync() => _tx.DisposeAsync(); // sin commit => rollback
    }

    private sealed class JoinedScope : ITransactionScope
    {
        public Task CommitAsync(CancellationToken ct = default) => Task.CompletedTask; // lo confirma quien la abrió
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
