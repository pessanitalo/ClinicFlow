using System.Text.RegularExpressions;
using ClinicFlow.Domain.Validation;

namespace ClinicFlow.Domain.ValueObjects;

/// <summary>
/// Value Object para endereços de e-mail. Garante formato válido e normalização (lowercase/trim).
/// </summary>
public sealed partial class Email : IEquatable<Email>
{
    public const int TamanhoMaximo = 256;

    public string Endereco { get; }

    private Email(string endereco) => Endereco = endereco;

    public static Email Criar(string? endereco)
    {
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(endereco), "O e-mail é obrigatório.");

        var normalizado = endereco!.Trim().ToLowerInvariant();

        DomainExceptionValidation.Quando(
            normalizado.Length > TamanhoMaximo,
            $"O e-mail não pode ter mais de {TamanhoMaximo} caracteres.");

        DomainExceptionValidation.Quando(!RegexEmail().IsMatch(normalizado), "O e-mail informado é inválido.");

        return new Email(normalizado);
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex RegexEmail();

    public bool Equals(Email? other) => other is not null && Endereco == other.Endereco;

    public override bool Equals(object? obj) => Equals(obj as Email);

    public override int GetHashCode() => Endereco.GetHashCode();

    public override string ToString() => Endereco;
}
