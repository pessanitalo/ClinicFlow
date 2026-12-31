using ClinicFlow.Domain.ContasRecebimento.Entities;

namespace ClinicFlow.Domain.Repositories;

public interface IContaRecebimentoRepository : IRepository<ContaRecebimento>
{
    Task<IReadOnlyList<ContaRecebimento>> ListarPorClinicaAsync(Guid clinicaId, CancellationToken cancellationToken = default);

    Task<ContaRecebimento?> ObterPorIdEClinicaAsync(Guid id, Guid clinicaId, CancellationToken cancellationToken = default);
}
