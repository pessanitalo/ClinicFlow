using ClinicFlow.Application.Common;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ContasRecebimento.Services;
using ClinicFlow.Domain.Repositories;

namespace ClinicFlow.Application.ContasRecebimento.UseCases;

public class DefinirContaPrincipalUseCase(
    IContaRecebimentoRepository repositorio,
    IContaRecebimentoDomainService contaRecebimentoDomainService,
    IClinicaContext clinicaContext) : IDefinirContaPrincipalUseCase
{
    public async Task<Result> ExecutarAsync(Guid contaId, CancellationToken cancellationToken = default)
    {
        var contas = await repositorio.ListarPorClinicaAsync(clinicaContext.ClinicaId, cancellationToken);

        var resultado = contaRecebimentoDomainService.DefinirComoPrincipal(contas, contaId);
        if (resultado.Falhou)
            return resultado;

        await repositorio.SalvarAlteracoesAsync(cancellationToken);

        return Result.Ok();
    }
}
