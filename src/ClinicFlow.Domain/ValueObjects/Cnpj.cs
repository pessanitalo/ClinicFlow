using System.Text.RegularExpressions;
using ClinicFlow.Domain.Validation;

namespace ClinicFlow.Domain.ValueObjects;

/// <summary>
/// Value Object para CNPJ. Armazena apenas os 14 dígitos numéricos (sem máscara),
/// a formatação para exibição é responsabilidade da camada de apresentação.
/// </summary>
public sealed partial class Cnpj : IEquatable<Cnpj>
{
    public const int Tamanho = 14;

    public string Numero { get; }

    private Cnpj(string numero) => Numero = numero;

    public static Cnpj Criar(string? numero)
    {
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(numero), "O CNPJ é obrigatório.");

        var somenteDigitos = RegexNaoDigito().Replace(numero!, string.Empty);

        DomainExceptionValidation.Quando(
            somenteDigitos.Length != Tamanho,
            $"O CNPJ deve conter exatamente {Tamanho} dígitos.");

        return new Cnpj(somenteDigitos);
    }

    [GeneratedRegex(@"\D")]
    private static partial Regex RegexNaoDigito();

    public bool Equals(Cnpj? other) => other is not null && Numero == other.Numero;

    public override bool Equals(object? obj) => Equals(obj as Cnpj);

    public override int GetHashCode() => Numero.GetHashCode();

    public override string ToString() => Numero;
}
