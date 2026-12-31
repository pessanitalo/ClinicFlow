using ClinicFlow.Application.Common;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.Repositories;

namespace ClinicFlow.Application.ConfiguracoesAtendimento.UseCases;

public class RemoverConfiguracaoAtendimentoUseCase(
    IConfiguracaoAtendimentoRepository repositorio, IClinicaContext clinicaContext) : IRemoverConfiguracaoAtendimentoUseCase
{
    public async Task<Result> ExecutarAsync(Guid configuracaoId, CancellationToken cancellationToken = default)
    {
        var configuracao = await repositorio.ObterPorIdEClinicaAsync(configuracaoId, clinicaContext.ClinicaId, cancellationToken);
        if (configuracao is null)
            return Result.Falha("Configuração de atendimento não encontrada.");

        repositorio.Remover(configuracao);
        await repositorio.SalvarAlteracoesAsync(cancellationToken);

        return Result.Ok();
    }
}
