using ClinicFlow.Domain.ConfiguracoesAtendimento.Entities;
using ClinicFlow.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Persistence.Repositories;

public class ConfiguracaoAtendimentoRepository : Repository<ConfiguracaoAtendimento>, IConfiguracaoAtendimentoRepository
{
    public ConfiguracaoAtendimentoRepository(ClinicFlowDbContext contexto) : base(contexto)
    {
    }

    public async Task<IReadOnlyList<ConfiguracaoAtendimento>> ListarPorClinicaAsync(Guid clinicaId, CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
            .Where(c => c.ClinicaId == clinicaId)
            .OrderBy(c => c.DiaSemana)
            .ToListAsync(cancellationToken);

    public Task<ConfiguracaoAtendimento?> ObterPorClinicaEDiaAsync(Guid clinicaId, DayOfWeek diaSemana, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(c => c.ClinicaId == clinicaId && c.DiaSemana == diaSemana, cancellationToken);

    public Task<ConfiguracaoAtendimento?> ObterPorIdEClinicaAsync(Guid id, Guid clinicaId, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(c => c.Id == id && c.ClinicaId == clinicaId, cancellationToken);
}
