using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.Api.Controllers;

/// <summary>Endpoint de teste de conectividade entre o Client (Blazor) e a Api (Fase 0).</summary>
[ApiController]
[Route("api/ping")]
public class PingController : ControllerBase
{
    [HttpGet]
    public ActionResult<object> Get() => Ok(new { status = "ok", horarioServidorUtc = DateTime.UtcNow });
}
