namespace ClinicFlow.Domain.Common;

/// <summary>
/// Representa o resultado de uma operação de domínio/aplicação, evitando o uso de exceções
/// para controle de fluxo em cenários de erro esperados (validação, regra de negócio violada, etc.).
/// </summary>
public class Result
{
    public bool Sucesso { get; }
    public string? Erro { get; }

    protected Result(bool sucesso, string? erro)
    {
        if (sucesso && !string.IsNullOrWhiteSpace(erro))
            throw new InvalidOperationException("Um resultado de sucesso não pode conter mensagem de erro.");

        if (!sucesso && string.IsNullOrWhiteSpace(erro))
            throw new InvalidOperationException("Um resultado de falha precisa conter uma mensagem de erro.");

        Sucesso = sucesso;
        Erro = erro;
    }

    public bool Falhou => !Sucesso;

    public static Result Ok() => new(true, null);

    public static Result Falha(string erro) => new(false, erro);

    public static Result<T> Ok<T>(T valor) => new(true, valor, null);

    public static Result<T> Falha<T>(string erro) => new(false, default, erro);
}

/// <summary>
/// Variante de <see cref="Result"/> que carrega um valor de retorno quando a operação é bem-sucedida.
/// </summary>
public sealed class Result<T> : Result
{
    private readonly T? _valor;

    internal Result(bool sucesso, T? valor, string? erro) : base(sucesso, erro) => _valor = valor;

    /// <summary>
    /// Valor produzido pela operação. Só deve ser acessado quando <see cref="Result.Sucesso"/> for verdadeiro.
    /// </summary>
    public T Valor => Sucesso
        ? _valor!
        : throw new InvalidOperationException("Não é possível acessar o valor de um resultado com falha.");
}
