using ClinicFlow.Application.ContasRecebimento.DTOs;
using ClinicFlow.Domain.ContasRecebimento.Entities;
using ClinicFlow.Domain.ValueObjects;
using FluentValidation;

namespace ClinicFlow.Application.ContasRecebimento.Validators;

public class CriarContaRecebimentoRequestValidator : AbstractValidator<CriarContaRecebimentoRequest>
{
    public CriarContaRecebimentoRequestValidator()
    {
        RuleFor(r => r.Descricao)
            .NotEmpty().WithMessage("A descrição da conta é obrigatória.")
            .MaximumLength(ContaRecebimento.TamanhoMaximoDescricao);

        RuleFor(r => r.Provedor)
            .IsInEnum();

        RuleFor(r => r.ChavePix)
            .NotEmpty().WithMessage("A chave Pix é obrigatória.")
            .MaximumLength(ChavePix.TamanhoMaximo);
    }
}
