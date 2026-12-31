using ClinicFlow.Application.Servicos.DTOs;
using ClinicFlow.Domain.Servicos.Entities;
using FluentValidation;

namespace ClinicFlow.Application.Servicos.Validators;

public class AtualizarServicoRequestValidator : AbstractValidator<AtualizarServicoRequest>
{
    public AtualizarServicoRequestValidator()
    {
        RuleFor(r => r.Id)
            .NotEmpty();

        RuleFor(r => r.Nome)
            .NotEmpty().WithMessage("O nome do serviço é obrigatório.")
            .MaximumLength(Servico.TamanhoMaximoNome);

        RuleFor(r => r.Descricao)
            .MaximumLength(Servico.TamanhoMaximoDescricao);

        RuleFor(r => r.Valor)
            .GreaterThan(0).WithMessage("O valor do serviço deve ser maior que zero.");

        RuleFor(r => r.DuracaoMinutos)
            .GreaterThan(0).WithMessage("A duração deve ser maior que zero minutos.")
            .When(r => r.DuracaoMinutos.HasValue);
    }
}
