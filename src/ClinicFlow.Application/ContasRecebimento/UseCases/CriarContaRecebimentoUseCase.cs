using ClinicFlow.Application.Common;
using ClinicFlow.Application.ContasRecebimento.DTOs;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ContasRecebimento.Entities;
using ClinicFlow.Domain.ContasRecebimento.Services;
using ClinicFlow.Domain.Repositories;
using ClinicFlow.Domain.Validation;
using FluentValidation;

namespace ClinicFlow.Application.ContasRecebimento.UseCases;

public class CriarContaRecebimentoUseCase(
    IContaRecebimentoRepository repositorio,
    IContaRecebimentoDomainService contaRecebimentoDomainService,
    IClinicaContext clinicaContext,
    IValidator<CriarContaRecebimentoRequest> validator) : ICriarContaRecebimentoUseCase
{
    public async Task<Result<ContaRecebimentoDto>> ExecutarAsync(CriarContaRecebimentoRequest request, CancellationToken cancellationToken = default)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return Result.Falha<ContaRecebimentoDto>(validacao.ParaMensagemUnica());

        try
        {
            // A conta é sempre criada como não-principal; caso o solicitante peça para que seja a principal,
            // a troca é feita através de ContaRecebimentoDomainService, que garante o invariante de
            // "só uma conta principal por clínica" (RF24) considerando também as contas já existentes.
            var conta = ContaRecebimento.Criar(
                clinicaContext.ClinicaId, request.Descricao, request.Provedor, request.ChavePix, principal: false);

            await repositorio.AdicionarAsync(conta, cancellationToken);

            if (request.Principal)
            {
                var contasExistentes = await repositorio.ListarPorClinicaAsync(clinicaContext.ClinicaId, cancellationToken);
                var resultadoPrincipal = contaRecebimentoDomainService.DefinirComoPrincipal([.. contasExistentes, conta], conta.Id);

                if (resultadoPrincipal.Falhou)
                    return Result.Falha<ContaRecebimentoDto>(resultadoPrincipal.Erro!);
            }

            await repositorio.SalvarAlteracoesAsync(cancellationToken);

            return Result.Ok(conta.ParaDto());
        }
        catch (DomainExceptionValidation ex)
        {
            return Result.Falha<ContaRecebimentoDto>(ex.Message);
        }
    }
}
