namespace CasoPractico2.Library.Interfaces;

public interface IUnitOfWork
{
    /// <summary>
    /// Abre una transacción sobre el mismo DbContext que usan los repositorios del scope actual.
    /// Si ya hay una transacción abierta, se une a ella (no abre otra).
    /// </summary>
    Task<ITransactionScope> BeginTransactionAsync(CancellationToken ct = default);
}

public interface ITransactionScope : IAsyncDisposable
{
    /// <summary>Confirma. Si el scope se libera sin llamar a Commit, se hace rollback.</summary>
    Task CommitAsync(CancellationToken ct = default);
}
