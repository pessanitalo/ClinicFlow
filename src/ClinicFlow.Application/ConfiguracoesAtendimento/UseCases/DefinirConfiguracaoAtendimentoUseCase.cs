using ClinicFlow.Application.Common;
using ClinicFlow.Application.ConfiguracoesAtendimento.DTOs;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ConfiguracoesAtendimento.Entities;
using ClinicFlow.Domain.Repositories;
using ClinicFlow.Domain.Validation;
using FluentValidation;

namespace ClinicFlow.Application.ConfiguracoesAtendimento.UseCases;

public class DefinirConfiguracaoAtendimentoUseCase(
    IConfiguracaoAtendimentoRepository repositorio,
    IClinicaContext clinicaContext,
    IValidator<DefinirConfiguracaoAtendimentoRequest> validator) : IDefinirConfiguracaoAtendimentoUseCase
{
    public async Task<Result<ConfiguracaoAtendimentoDto>> ExecutarAsync(
        DefinirConfiguracaoAtendimentoRequest request, CancellationToken cancellationToken = default)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return Result.Falha<ConfiguracaoAtendimentoDto>(validacao.ParaMensagemUnica());

        try
        {
            var existente = await repositorio.ObterPorClinicaEDiaAsync(clinicaContext.ClinicaId, request.DiaSemana, cancellationToken);

            if (existente is null)
            {
                var nova = ConfiguracaoAtendimento.Criar(
                    clinicaContext.ClinicaId, request.DiaSemana, request.HoraInicio, request.HoraFim,
                    request.DuracaoSlotMinutos, request.PausaInicio, request.PausaFim);

                await repositorio.AdicionarAsync(nova, cancellationToken);
                await repositorio.SalvarAlteracoesAsync(cancellationToken);

                return Result.Ok(nova.ParaDto());
            }

            existente.Atualizar(request.HoraInicio, request.HoraFim, request.DuracaoSlotMinutos, request.PausaInicio, request.PausaFim);

            repositorio.Atualizar(existente);
            await repositorio.SalvarAlteracoesAsync(cancellationToken);

            return Result.Ok(existente.ParaDto());
        }
        catch (DomainExceptionValidation ex)
        {
            return Result.Falha<ConfiguracaoAtendimentoDto>(ex.Message);
        }
    }
}
