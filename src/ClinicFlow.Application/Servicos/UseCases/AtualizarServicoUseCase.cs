using ClinicFlow.Application.Common;
using ClinicFlow.Application.Servicos.DTOs;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.Repositories;
using ClinicFlow.Domain.Validation;
using FluentValidation;

namespace ClinicFlow.Application.Servicos.UseCases;

public class AtualizarServicoUseCase(
    IServicoRepository repositorio,
    IClinicaContext clinicaContext,
    IValidator<AtualizarServicoRequest> validator) : IAtualizarServicoUseCase
{
    public async Task<Result<ServicoDto>> ExecutarAsync(AtualizarServicoRequest request, CancellationToken cancellationToken = default)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return Result.Falha<ServicoDto>(validacao.ParaMensagemUnica());

        var servico = await repositorio.ObterPorIdEClinicaAsync(request.Id, clinicaContext.ClinicaId, cancellationToken);
        if (servico is null)
            return Result.Falha<ServicoDto>("Serviço não encontrado.");

        try
        {
            servico.Atualizar(request.Nome, request.Descricao, request.Valor, request.DuracaoMinutos);

            repositorio.Atualizar(servico);
            await repositorio.SalvarAlteracoesAsync(cancellationToken);

            return Result.Ok(servico.ParaDto());
        }
        catch (DomainExceptionValidation ex)
        {
            return Result.Falha<ServicoDto>(ex.Message);
        }
    }
}
