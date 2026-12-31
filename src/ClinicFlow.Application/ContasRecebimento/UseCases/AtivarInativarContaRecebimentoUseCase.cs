using ClinicFlow.Application.Common;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.Repositories;
using ClinicFlow.Domain.Validation;

namespace ClinicFlow.Application.ContasRecebimento.UseCases;

public class AtivarInativarContaRecebimentoUseCase(
    IContaRecebimentoRepository repositorio, IClinicaContext clinicaContext) : IAtivarInativarContaRecebimentoUseCase
{
    public async Task<Result> ExecutarAsync(Guid contaId, bool ativar, CancellationToken cancellationToken = default)
    {
        var conta = await repositorio.ObterPorIdEClinicaAsync(contaId, clinicaContext.ClinicaId, cancellationToken);
        if (conta is null)
            return Result.Falha("Conta de recebimento não encontrada.");

        try
        {
            if (ativar)
                conta.Ativar();
            else
                conta.Inativar();

            repositorio.Atualizar(conta);
            await repositorio.SalvarAlteracoesAsync(cancellationToken);

            return Result.Ok();
        }
        catch (DomainExceptionValidation ex)
        {
            return Result.Falha(ex.Message);
        }
    }
}
