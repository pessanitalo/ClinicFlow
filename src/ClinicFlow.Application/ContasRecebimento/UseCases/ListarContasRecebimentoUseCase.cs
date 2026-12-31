using ClinicFlow.Application.Common;
using ClinicFlow.Application.ContasRecebimento.DTOs;
using ClinicFlow.Domain.Repositories;

namespace ClinicFlow.Application.ContasRecebimento.UseCases;

public class ListarContasRecebimentoUseCase(
    IContaRecebimentoRepository repositorio, IClinicaContext clinicaContext) : IListarContasRecebimentoUseCase
{
    public async Task<IReadOnlyList<ContaRecebimentoDto>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var contas = await repositorio.ListarPorClinicaAsync(clinicaContext.ClinicaId, cancellationToken);
        return contas.Select(c => c.ParaDto()).ToList();
    }
}
