using ClinicFlow.Application.Common;
using ClinicFlow.Application.ConfiguracoesAtendimento.DTOs;
using ClinicFlow.Domain.Repositories;

namespace ClinicFlow.Application.ConfiguracoesAtendimento.UseCases;

public class ListarConfiguracoesAtendimentoUseCase(
    IConfiguracaoAtendimentoRepository repositorio, IClinicaContext clinicaContext) : IListarConfiguracoesAtendimentoUseCase
{
    public async Task<IReadOnlyList<ConfiguracaoAtendimentoDto>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var configuracoes = await repositorio.ListarPorClinicaAsync(clinicaContext.ClinicaId, cancellationToken);
        return configuracoes.Select(c => c.ParaDto()).ToList();
    }
}
