using ClinicFlow.Domain.Agendamentos.Entities;

namespace ClinicFlow.Domain.Repositories;

public interface IAgendamentoRepository : IRepository<Agendamento>
{
    /// <summary>Agendamentos que ocupam horário (Pendente/Confirmado) em uma clínica, num intervalo de datas (usado no cálculo de slots — Fase 3).</summary>
    Task<IReadOnlyList<Agendamento>> ListarOcupadosPorClinicaEPeriodoAsync(
        Guid clinicaId, DateTime inicioUtc, DateTime fimUtc, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Agendamento>> ListarPendentesExpiradosAsync(DateTime referenciaUtc, CancellationToken cancellationToken = default);
}
