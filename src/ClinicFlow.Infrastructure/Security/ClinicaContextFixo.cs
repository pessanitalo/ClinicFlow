using ClinicFlow.Application.Common;
using ClinicFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Security;

/// <summary>
/// Implementação provisória de <see cref="IClinicaContext"/> enquanto não há login real (Fase 5).
/// Resolve a "clínica atual" como a primeira clínica cadastrada no banco — suficiente para
/// desenvolver e testar o painel administrativo com uma única clínica ativa por vez.
/// Quando o login via Google for implementado, esta classe será substituída por uma implementação
/// baseada nas claims do usuário autenticado, sem exigir mudanças nos casos de uso que consomem a interface.
/// </summary>
public class ClinicaContextFixo : IClinicaContext
{
    private readonly ClinicFlowDbContext _contexto;
    private Guid? _clinicaIdResolvida;

    public ClinicaContextFixo(ClinicFlowDbContext contexto)
    {
        _contexto = contexto;
    }

    public Guid ClinicaId => _clinicaIdResolvida ??= ResolverClinicaAtual();

    private Guid ResolverClinicaAtual()
    {
        var id = _contexto.Clinicas
            .AsNoTracking()
            .OrderBy(c => c.DataCriacaoUtc)
            .Select(c => c.Id)
            .FirstOrDefault();

        if (id == Guid.Empty)
            throw new InvalidOperationException(
                "Nenhuma clínica cadastrada. Execute a aplicação para que o seed de dados seja criado antes de usar o painel administrativo.");

        return id;
    }
}
