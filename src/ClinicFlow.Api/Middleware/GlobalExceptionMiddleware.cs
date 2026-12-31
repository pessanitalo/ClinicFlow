using System.Net;
using ClinicFlow.Domain.Validation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.Api.Middleware;

/// <summary>
/// Captura qualquer exceção não tratada e a converte em uma resposta <see cref="ProblemDetails"/>
/// consistente, evitando que detalhes internos (stack trace, etc.) sejam expostos ao cliente.
/// Regras de negócio esperadas devem retornar <see cref="ClinicFlow.Domain.Common.Result"/> em vez de
/// lançar exceção — este middleware é a rede de segurança para invariantes de domínio violados
/// (<see cref="DomainExceptionValidation"/>) e falhas inesperadas.
/// </summary>
public class GlobalExceptionMiddleware(RequestDelegate proximo, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await proximo(context);
        }
        catch (DomainExceptionValidation ex)
        {
            logger.LogWarning(ex, "Violação de regra de domínio.");
            await EscreverProblemaAsync(context, HttpStatusCode.BadRequest, "Regra de negócio violada", ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro não tratado ao processar a requisição.");
            await EscreverProblemaAsync(context, HttpStatusCode.InternalServerError, "Erro interno", "Ocorreu um erro inesperado ao processar a requisição.");
        }
    }

    private static async Task EscreverProblemaAsync(HttpContext context, HttpStatusCode statusCode, string titulo, string detalhe)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var problema = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = titulo,
            Detail = detalhe,
        };

        await context.Response.WriteAsJsonAsync(problema);
    }
}
