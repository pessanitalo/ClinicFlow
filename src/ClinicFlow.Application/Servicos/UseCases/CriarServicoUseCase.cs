using ClinicFlow.Application.Common;
using ClinicFlow.Application.Servicos.DTOs;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.Repositories;
using ClinicFlow.Domain.Servicos.Entities;
using ClinicFlow.Domain.Validation;
using FluentValidation;

namespace ClinicFlow.Application.Servicos.UseCases;

public class CriarServicoUseCase(
    IServicoRepository repositorio,
    IClinicaContext clinicaContext,
    IValidator<CriarServicoRequest> validator) : ICriarServicoUseCase
{
    public async Task<Result<ServicoDto>> ExecutarAsync(CriarServicoRequest request, CancellationToken cancellationToken = default)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return Result.Falha<ServicoDto>(validacao.ParaMensagemUnica());

        try
        {
            var servico = Servico.Criar(clinicaContext.ClinicaId, request.Nome, request.Descricao, request.Valor, request.DuracaoMinutos);

            await repositorio.AdicionarAsync(servico, cancellationToken);
            await repositorio.SalvarAlteracoesAsync(cancellationToken);

            return Result.Ok(servico.ParaDto());
        }
        catch (DomainExceptionValidation ex)
        {
            return Result.Falha<ServicoDto>(ex.Message);
        }
    }
}
