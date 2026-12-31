using ClinicFlow.Domain.Pagamentos.Entities;

namespace ClinicFlow.Domain.Repositories;

public interface IPagamentoRepository : IRepository<Pagamento>
{
    Task<Pagamento?> ObterPorAgendamentoIdAsync(Guid agendamentoId, CancellationToken cancellationToken = default);

    Task<Pagamento?> ObterPorReferenciaExternaAsync(string referenciaExterna, CancellationToken cancellationToken = default);
}
