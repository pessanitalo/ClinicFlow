using ClinicFlow.Application.Common;
using ClinicFlow.Application.ContasRecebimento.DTOs;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.Repositories;
using ClinicFlow.Domain.Validation;
using FluentValidation;

namespace ClinicFlow.Application.ContasRecebimento.UseCases;

public class AtualizarContaRecebimentoUseCase(
    IContaRecebimentoRepository repositorio,
    IClinicaContext clinicaContext,
    IValidator<AtualizarContaRecebimentoRequest> validator) : IAtualizarContaRecebimentoUseCase
{
    public async Task<Result<ContaRecebimentoDto>> ExecutarAsync(AtualizarContaRecebimentoRequest request, CancellationToken cancellationToken = default)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return Result.Falha<ContaRecebimentoDto>(validacao.ParaMensagemUnica());

        var conta = await repositorio.ObterPorIdEClinicaAsync(request.Id, clinicaContext.ClinicaId, cancellationToken);
        if (conta is null)
            return Result.Falha<ContaRecebimentoDto>("Conta de recebimento não encontrada.");

        try
        {
            conta.Atualizar(request.Descricao, request.Provedor, request.ChavePix);

            repositorio.Atualizar(conta);
            await repositorio.SalvarAlteracoesAsync(cancellationToken);

            return Result.Ok(conta.ParaDto());
        }
        catch (DomainExceptionValidation ex)
        {
            return Result.Falha<ContaRecebimentoDto>(ex.Message);
        }
    }
}
