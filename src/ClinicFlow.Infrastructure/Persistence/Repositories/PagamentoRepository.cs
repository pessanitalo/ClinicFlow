using ClinicFlow.Domain.Pagamentos.Entities;
using ClinicFlow.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Persistence.Repositories;

public class PagamentoRepository : Repository<Pagamento>, IPagamentoRepository
{
    public PagamentoRepository(ClinicFlowDbContext contexto) : base(contexto)
    {
    }

    public Task<Pagamento?> ObterPorAgendamentoIdAsync(Guid agendamentoId, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(p => p.AgendamentoId == agendamentoId, cancellationToken);

    public Task<Pagamento?> ObterPorReferenciaExternaAsync(string referenciaExterna, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(p => p.ReferenciaExterna == referenciaExterna, cancellationToken);
}
