using ClinicFlow.Api.Common;
using ClinicFlow.Application.ContasRecebimento.DTOs;
using ClinicFlow.Application.ContasRecebimento.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.Api.Controllers;

/// <summary>Contas/chaves de recebimento Pix da clínica (RF23-RF25).</summary>
[ApiController]
[Route("api/contas-recebimento")]
public class ContasRecebimentoController(
    IListarContasRecebimentoUseCase listarContas,
    ICriarContaRecebimentoUseCase criarConta,
    IAtualizarContaRecebimentoUseCase atualizarConta,
    IAtivarInativarContaRecebimentoUseCase ativarInativarConta,
    IDefinirContaPrincipalUseCase definirContaPrincipal) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ContaRecebimentoDto>>> Listar(CancellationToken cancellationToken = default) =>
        Ok(await listarContas.ExecutarAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<ContaRecebimentoDto>> Criar(
        [FromBody] CriarContaRecebimentoRequest request, CancellationToken cancellationToken = default) =>
        (await criarConta.ExecutarAsync(request, cancellationToken)).ParaActionResult();

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ContaRecebimentoDto>> Atualizar(
        [FromRoute] Guid id, [FromBody] AtualizarContaRecebimentoRequest request, CancellationToken cancellationToken = default)
    {
        if (id != request.Id)
            return BadRequest(new ErroRespostaDto("O id da rota não corresponde ao id informado no corpo da requisição."));

        return (await atualizarConta.ExecutarAsync(request, cancellationToken)).ParaActionResult();
    }

    [HttpPatch("{id:guid}/ativar")]
    public async Task<ActionResult> Ativar([FromRoute] Guid id, CancellationToken cancellationToken = default) =>
        (await ativarInativarConta.ExecutarAsync(id, ativar: true, cancellationToken)).ParaActionResult();

    [HttpPatch("{id:guid}/inativar")]
    public async Task<ActionResult> Inativar([FromRoute] Guid id, CancellationToken cancellationToken = default) =>
        (await ativarInativarConta.ExecutarAsync(id, ativar: false, cancellationToken)).ParaActionResult();

    [HttpPatch("{id:guid}/definir-principal")]
    public async Task<ActionResult> DefinirPrincipal([FromRoute] Guid id, CancellationToken cancellationToken = default) =>
        (await definirContaPrincipal.ExecutarAsync(id, cancellationToken)).ParaActionResult();
}
