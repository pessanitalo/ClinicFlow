using ClinicFlow.Domain.Common;

namespace ClinicFlow.Application.ContasRecebimento.UseCases;

public interface IAtivarInativarContaRecebimentoUseCase
{
    /// <summary>A conta principal não pode ser inativada diretamente — defina outra como principal antes (RF24/RF25).</summary>
    Task<Result> ExecutarAsync(Guid contaId, bool ativar, CancellationToken cancellationToken = default);
}
