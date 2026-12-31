using ClinicFlow.Application.Servicos.DTOs;

namespace ClinicFlow.Application.Servicos.UseCases;

public interface IListarServicosUseCase
{
    /// <summary>Lista os serviços da clínica atual. Serviços inativos só aparecem quando <paramref name="apenasAtivos"/> é falso (RF06).</summary>
    Task<IReadOnlyList<ServicoDto>> ExecutarAsync(bool apenasAtivos, CancellationToken cancellationToken = default);
}
