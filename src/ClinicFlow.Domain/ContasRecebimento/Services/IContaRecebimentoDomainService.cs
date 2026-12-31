using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ContasRecebimento.Entities;

namespace ClinicFlow.Domain.ContasRecebimento.Services;

/// <summary>
/// Regras de domínio que dependem do conjunto de contas de recebimento de uma clínica,
/// e não apenas de uma conta isolada (RF24).
/// </summary>
public interface IContaRecebimentoDomainService
{
    /// <summary>
    /// Define <paramref name="contaId"/> como a conta principal entre as <paramref name="contasDaClinica"/>,
    /// removendo o status de principal de qualquer outra conta que o possua.
    /// </summary>
    Result DefinirComoPrincipal(IReadOnlyCollection<ContaRecebimento> contasDaClinica, Guid contaId);
}
