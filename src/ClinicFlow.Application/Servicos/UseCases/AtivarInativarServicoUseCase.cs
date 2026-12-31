using ClinicFlow.Application.Common;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.Repositories;

namespace ClinicFlow.Application.Servicos.UseCases;

public class AtivarInativarServicoUseCase(IServicoRepository repositorio, IClinicaContext clinicaContext) : IAtivarInativarServicoUseCase
{
    public async Task<Result> ExecutarAsync(Guid servicoId, bool ativar, CancellationToken cancellationToken = default)
    {
        var servico = await repositorio.ObterPorIdEClinicaAsync(servicoId, clinicaContext.ClinicaId, cancellationToken);
        if (servico is null)
            return Result.Falha("Serviço não encontrado.");

        if (ativar)
            servico.Ativar();
        else
            servico.Inativar();

        repositorio.Atualizar(servico);
        await repositorio.SalvarAlteracoesAsync(cancellationToken);

        return Result.Ok();
    }
}
