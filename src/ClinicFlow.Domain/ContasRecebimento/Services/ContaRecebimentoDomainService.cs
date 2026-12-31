using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ContasRecebimento.Entities;

namespace ClinicFlow.Domain.ContasRecebimento.Services;

public class ContaRecebimentoDomainService : IContaRecebimentoDomainService
{
    public Result DefinirComoPrincipal(IReadOnlyCollection<ContaRecebimento> contasDaClinica, Guid contaId)
    {
        var conta = contasDaClinica.FirstOrDefault(c => c.Id == contaId);

        if (conta is null)
            return Result.Falha("Conta de recebimento não encontrada para esta clínica.");

        if (!conta.Ativo)
            return Result.Falha("Não é possível definir uma conta inativa como principal.");

        foreach (var outra in contasDaClinica.Where(c => c.Id != contaId && c.Principal))
            outra.RemoverComoPrincipal();

        conta.DefinirComoPrincipal();

        return Result.Ok();
    }
}
