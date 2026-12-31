using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementação genérica das operações básicas de <see cref="IRepository{TEntidade}"/>,
/// reaproveitada por todos os repositórios específicos para evitar duplicação de CRUD.
/// </summary>
public abstract class Repository<TEntidade> : IRepository<TEntidade> where TEntidade : EntidadeBase
{
    protected readonly ClinicFlowDbContext Contexto;
    protected readonly DbSet<TEntidade> DbSet;

    protected Repository(ClinicFlowDbContext contexto)
    {
        Contexto = contexto;
        DbSet = contexto.Set<TEntidade>();
    }

    public virtual Task<TEntidade?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public virtual async Task AdicionarAsync(TEntidade entidade, CancellationToken cancellationToken = default) =>
        await DbSet.AddAsync(entidade, cancellationToken);

    public virtual void Atualizar(TEntidade entidade) => DbSet.Update(entidade);

    public virtual void Remover(TEntidade entidade) => DbSet.Remove(entidade);

    public virtual Task<int> SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        Contexto.SaveChangesAsync(cancellationToken);
}
