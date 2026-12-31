using ClinicFlow.Domain.ContasRecebimento.Entities;
using ClinicFlow.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Persistence.Repositories;

public class ContaRecebimentoRepository : Repository<ContaRecebimento>, IContaRecebimentoRepository
{
    public ContaRecebimentoRepository(ClinicFlowDbContext contexto) : base(contexto)
    {
    }

    public async Task<IReadOnlyList<ContaRecebimento>> ListarPorClinicaAsync(Guid clinicaId, CancellationToken cancellationToken = default) =>
        await DbSet
            .Where(c => c.ClinicaId == clinicaId)
            .OrderByDescending(c => c.Principal)
            .ThenBy(c => c.Descricao)
            .ToListAsync(cancellationToken);

    public Task<ContaRecebimento?> ObterPorIdEClinicaAsync(Guid id, Guid clinicaId, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(c => c.Id == id && c.ClinicaId == clinicaId, cancellationToken);
}
