using ClinicFlow.Domain.Validation;

namespace ClinicFlow.Domain.ValueObjects;

/// <summary>
/// Value Object para chave Pix. A chave pode ser CPF/CNPJ, e-mail, telefone ou chave aleatória (EVP),
/// por isso a validação aqui se limita a tamanho e preenchimento — a validação específica por tipo
/// de chave fica a cargo do provedor de pagamento no momento da cobrança (Fase 4).
/// </summary>
public sealed class ChavePix : IEquatable<ChavePix>
{
    public const int TamanhoMaximo = 140;

    public string Valor { get; }

    private ChavePix(string valor) => Valor = valor;

    public static ChavePix Criar(string? valor)
    {
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(valor), "A chave Pix é obrigatória.");

        var normalizado = valor!.Trim();

        DomainExceptionValidation.Quando(
            normalizado.Length > TamanhoMaximo,
            $"A chave Pix não pode ter mais de {TamanhoMaximo} caracteres.");

        return new ChavePix(normalizado);
    }

    public bool Equals(ChavePix? other) => other is not null && Valor == other.Valor;

    public override bool Equals(object? obj) => Equals(obj as ChavePix);

    public override int GetHashCode() => Valor.GetHashCode();

    public override string ToString() => Valor;
}
