using ClinicFlow.Domain.ConfiguracoesAtendimento.Entities;

namespace ClinicFlow.Domain.Repositories;

public interface IConfiguracaoAtendimentoRepository : IRepository<ConfiguracaoAtendimento>
{
    Task<IReadOnlyList<ConfiguracaoAtendimento>> ListarPorClinicaAsync(Guid clinicaId, CancellationToken cancellationToken = default);

    Task<ConfiguracaoAtendimento?> ObterPorClinicaEDiaAsync(Guid clinicaId, DayOfWeek diaSemana, CancellationToken cancellationToken = default);

    Task<ConfiguracaoAtendimento?> ObterPorIdEClinicaAsync(Guid id, Guid clinicaId, CancellationToken cancellationToken = default);
}
