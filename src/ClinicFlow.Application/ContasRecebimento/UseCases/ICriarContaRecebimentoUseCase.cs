using ClinicFlow.Application.ContasRecebimento.DTOs;
using ClinicFlow.Domain.Common;

namespace ClinicFlow.Application.ContasRecebimento.UseCases;

public interface ICriarContaRecebimentoUseCase
{
    Task<Result<ContaRecebimentoDto>> ExecutarAsync(CriarContaRecebimentoRequest request, CancellationToken cancellationToken = default);
}
