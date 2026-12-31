using ClinicFlow.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.Api.Common;

/// <summary>
/// Converte o <see cref="Result"/> retornado pelos casos de uso da Application em respostas HTTP,
/// evitando repetir a mesma lógica de "se falhou, 400; se ok, 200/204" em cada controller.
/// </summary>
public static class ResultActionResultExtensions
{
    public static ActionResult ParaActionResult(this Result resultado) =>
        resultado.Sucesso
            ? new NoContentResult()
            : new BadRequestObjectResult(new ErroRespostaDto(resultado.Erro!));

    public static ActionResult<T> ParaActionResult<T>(this Result<T> resultado) =>
        resultado.Sucesso
            ? new OkObjectResult(resultado.Valor)
            : new BadRequestObjectResult(new ErroRespostaDto(resultado.Erro!));
}

public record ErroRespostaDto(string Erro);
