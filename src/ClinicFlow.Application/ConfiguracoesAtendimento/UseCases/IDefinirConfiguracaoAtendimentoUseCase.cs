using ClinicFlow.Application.ConfiguracoesAtendimento.DTOs;
using ClinicFlow.Domain.Common;

namespace ClinicFlow.Application.ConfiguracoesAtendimento.UseCases;

public interface IDefinirConfiguracaoAtendimentoUseCase
{
    Task<Result<ConfiguracaoAtendimentoDto>> ExecutarAsync(
        DefinirConfiguracaoAtendimentoRequest request, CancellationToken cancellationToken = default);
}
