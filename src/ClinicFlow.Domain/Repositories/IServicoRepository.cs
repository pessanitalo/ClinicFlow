using ClinicFlow.Domain.Servicos.Entities;

namespace ClinicFlow.Domain.Repositories;

public interface IServicoRepository : IRepository<Servico>
{
    /// <summary>Lista os serviços de uma clínica (RN05 — isolamento entre clínicas).</summary>
    Task<IReadOnlyList<Servico>> ListarPorClinicaAsync(Guid clinicaId, bool apenasAtivos = false, CancellationToken cancellationToken = default);

    Task<Servico?> ObterPorIdEClinicaAsync(Guid id, Guid clinicaId, CancellationToken cancellationToken = default);
}
