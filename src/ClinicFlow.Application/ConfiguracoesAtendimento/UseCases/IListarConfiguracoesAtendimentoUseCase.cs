using ClinicFlow.Application.ConfiguracoesAtendimento.DTOs;

namespace ClinicFlow.Application.ConfiguracoesAtendimento.UseCases;

public interface IListarConfiguracoesAtendimentoUseCase
{
    Task<IReadOnlyList<ConfiguracaoAtendimentoDto>> ExecutarAsync(CancellationToken cancellationToken = default);
}
