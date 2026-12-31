using ClinicFlow.Domain.Agendamentos.Entities;
using ClinicFlow.Domain.Agendamentos.Enums;
using ClinicFlow.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Persistence.Repositories;

public class AgendamentoRepository : Repository<Agendamento>, IAgendamentoRepository
{
    public AgendamentoRepository(ClinicFlowDbContext contexto) : base(contexto)
    {
    }

    public async Task<IReadOnlyList<Agendamento>> ListarOcupadosPorClinicaEPeriodoAsync(
        Guid clinicaId, DateTime inicioUtc, DateTime fimUtc, CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
            .Where(a => a.ClinicaId == clinicaId
                && a.DataHoraInicioUtc < fimUtc
                && a.DataHoraFimUtc > inicioUtc
                && (a.Status == StatusAgendamento.Pendente || a.Status == StatusAgendamento.Confirmado))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Agendamento>> ListarPendentesExpiradosAsync(DateTime referenciaUtc, CancellationToken cancellationToken = default) =>
        await DbSet
            .Where(a => a.Status == StatusAgendamento.Pendente && a.ExpiraEmUtc != null && a.ExpiraEmUtc <= referenciaUtc)
            .ToListAsync(cancellationToken);
}
