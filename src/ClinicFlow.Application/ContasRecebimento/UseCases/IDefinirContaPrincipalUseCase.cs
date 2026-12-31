using ClinicFlow.Domain.Common;

namespace ClinicFlow.Application.ContasRecebimento.UseCases;

public interface IDefinirContaPrincipalUseCase
{
    /// <summary>Define a conta como principal, removendo automaticamente esse status de qualquer outra (RF24).</summary>
    Task<Result> ExecutarAsync(Guid contaId, CancellationToken cancellationToken = default);
}
