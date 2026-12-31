using ClinicFlow.Application.ContasRecebimento.DTOs;
using ClinicFlow.Domain.Common;

namespace ClinicFlow.Application.ContasRecebimento.UseCases;

public interface IAtualizarContaRecebimentoUseCase
{
    Task<Result<ContaRecebimentoDto>> ExecutarAsync(AtualizarContaRecebimentoRequest request, CancellationToken cancellationToken = default);
}
