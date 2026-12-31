using ClinicFlow.Application.ContasRecebimento.DTOs;

namespace ClinicFlow.Application.ContasRecebimento.UseCases;

public interface IListarContasRecebimentoUseCase
{
    Task<IReadOnlyList<ContaRecebimentoDto>> ExecutarAsync(CancellationToken cancellationToken = default);
}
