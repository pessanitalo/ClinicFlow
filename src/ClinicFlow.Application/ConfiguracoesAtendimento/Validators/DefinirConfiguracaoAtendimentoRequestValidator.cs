using ClinicFlow.Application.ConfiguracoesAtendimento.DTOs;
using FluentValidation;

namespace ClinicFlow.Application.ConfiguracoesAtendimento.Validators;

public class DefinirConfiguracaoAtendimentoRequestValidator : AbstractValidator<DefinirConfiguracaoAtendimentoRequest>
{
    public DefinirConfiguracaoAtendimentoRequestValidator()
    {
        RuleFor(r => r.DiaSemana)
            .IsInEnum();

        RuleFor(r => r.DuracaoSlotMinutos)
            .GreaterThan(0).WithMessage("A duração do slot deve ser maior que zero minutos.");

        RuleFor(r => r.HoraFim)
            .GreaterThan(r => r.HoraInicio).WithMessage("O horário de término deve ser após o horário de início.");

        RuleFor(r => r.PausaFim)
            .NotNull().WithMessage("Ao informar o início da pausa, o fim também deve ser informado.")
            .When(r => r.PausaInicio.HasValue);

        RuleFor(r => r.PausaInicio)
            .NotNull().WithMessage("Ao informar o fim da pausa, o início também deve ser informado.")
            .When(r => r.PausaFim.HasValue);

        RuleFor(r => r.PausaFim)
            .GreaterThan(r => r.PausaInicio!.Value)
            .WithMessage("O fim da pausa deve ser após o início da pausa.")
            .When(r => r.PausaInicio.HasValue && r.PausaFim.HasValue);
    }
}
