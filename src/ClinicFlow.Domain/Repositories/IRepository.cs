using ClinicFlow.Domain.Common;

namespace ClinicFlow.Domain.Repositories;

/// <summary>
/// Operações básicas de persistência comuns a todos os agregados. Repositórios específicos
/// estendem esta interface para adicionar consultas próprias do seu agregado (ex.: filtro por clínica).
/// </summary>
public interface IRepository<TEntidade> where TEntidade : EntidadeBase
{
    Task<TEntidade?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AdicionarAsync(TEntidade entidade, CancellationToken cancellationToken = default);

    void Atualizar(TEntidade entidade);

    void Remover(TEntidade entidade);

    Task<int> SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
