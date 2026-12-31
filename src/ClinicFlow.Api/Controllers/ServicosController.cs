using ClinicFlow.Api.Common;
using ClinicFlow.Application.Servicos.DTOs;
using ClinicFlow.Application.Servicos.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.Api.Controllers;

/// <summary>Gestão de serviços da clínica (RF03-RF06).</summary>
[ApiController]
[Route("api/servicos")]
public class ServicosController(
    IListarServicosUseCase listarServicos,
    ICriarServicoUseCase criarServico,
    IAtualizarServicoUseCase atualizarServico,
    IAtivarInativarServicoUseCase ativarInativarServico) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ServicoDto>>> Listar(
        [FromQuery] bool apenasAtivos = false, CancellationToken cancellationToken = default) =>
        Ok(await listarServicos.ExecutarAsync(apenasAtivos, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<ServicoDto>> Criar(
        [FromBody] CriarServicoRequest request, CancellationToken cancellationToken = default) =>
        (await criarServico.ExecutarAsync(request, cancellationToken)).ParaActionResult();

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ServicoDto>> Atualizar(
        [FromRoute] Guid id, [FromBody] AtualizarServicoRequest request, CancellationToken cancellationToken = default)
    {
        if (id != request.Id)
            return BadRequest(new ErroRespostaDto("O id da rota não corresponde ao id informado no corpo da requisição."));

        return (await atualizarServico.ExecutarAsync(request, cancellationToken)).ParaActionResult();
    }

    [HttpPatch("{id:guid}/ativar")]
    public async Task<ActionResult> Ativar([FromRoute] Guid id, CancellationToken cancellationToken = default) =>
        (await ativarInativarServico.ExecutarAsync(id, ativar: true, cancellationToken)).ParaActionResult();

    [HttpPatch("{id:guid}/inativar")]
    public async Task<ActionResult> Inativar([FromRoute] Guid id, CancellationToken cancellationToken = default) =>
        (await ativarInativarServico.ExecutarAsync(id, ativar: false, cancellationToken)).ParaActionResult();
}
