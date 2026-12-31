using ClinicFlow.Api.Common;
using ClinicFlow.Application.ConfiguracoesAtendimento.DTOs;
using ClinicFlow.Application.ConfiguracoesAtendimento.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.Api.Controllers;

/// <summary>Configuração da agenda de atendimento da clínica, por dia da semana (RF07-RF09).</summary>
[ApiController]
[Route("api/configuracoes-atendimento")]
public class ConfiguracoesAtendimentoController(
    IListarConfiguracoesAtendimentoUseCase listarConfiguracoes,
    IDefinirConfiguracaoAtendimentoUseCase definirConfiguracao,
    IRemoverConfiguracaoAtendimentoUseCase removerConfiguracao) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ConfiguracaoAtendimentoDto>>> Listar(CancellationToken cancellationToken = default) =>
        Ok(await listarConfiguracoes.ExecutarAsync(cancellationToken));

    /// <summary>Cria ou atualiza (upsert) a configuração de um dia da semana.</summary>
    [HttpPut]
    public async Task<ActionResult<ConfiguracaoAtendimentoDto>> Definir(
        [FromBody] DefinirConfiguracaoAtendimentoRequest request, CancellationToken cancellationToken = default) =>
        (await definirConfiguracao.ExecutarAsync(request, cancellationToken)).ParaActionResult();

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Remover([FromRoute] Guid id, CancellationToken cancellationToken = default) =>
        (await removerConfiguracao.ExecutarAsync(id, cancellationToken)).ParaActionResult();
}
