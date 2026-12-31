using ClinicFlow.Domain.Common;

namespace ClinicFlow.Application.ConfiguracoesAtendimento.UseCases;

public interface IRemoverConfiguracaoAtendimentoUseCase
{
    /// <summary>Remove a configuração de um dia da semana — a clínica deixa de atender nesse dia.</summary>
    Task<Result> ExecutarAsync(Guid configuracaoId, CancellationToken cancellationToken = default);
}
