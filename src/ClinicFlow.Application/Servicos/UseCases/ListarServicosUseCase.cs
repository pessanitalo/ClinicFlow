using ClinicFlow.Application.Common;
using ClinicFlow.Application.Servicos.DTOs;
using ClinicFlow.Domain.Repositories;

namespace ClinicFlow.Application.Servicos.UseCases;

public class ListarServicosUseCase(IServicoRepository repositorio, IClinicaContext clinicaContext) : IListarServicosUseCase
{
    public async Task<IReadOnlyList<ServicoDto>> ExecutarAsync(bool apenasAtivos, CancellationToken cancellationToken = default)
    {
        var servicos = await repositorio.ListarPorClinicaAsync(clinicaContext.ClinicaId, apenasAtivos, cancellationToken);
        return servicos.Select(s => s.ParaDto()).ToList();
    }
}
