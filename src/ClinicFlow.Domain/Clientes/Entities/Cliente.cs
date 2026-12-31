using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ValueObjects;
using ClinicFlow.Domain.Validation;

namespace ClinicFlow.Domain.Clientes.Entities;

/// <summary>
/// Cliente/paciente que agenda atendimentos. O vínculo com a conta Google (login OAuth)
/// é opcional nesta fase — será obrigatório a partir da Fase 5, quando o login real for implementado.
/// </summary>
public class Cliente : EntidadeBase
{
    public const int TamanhoMaximoNome = 150;
    public const int TamanhoMaximoTelefone = 20;
    public const int TamanhoMaximoGoogleId = 100;

    public string Nome { get; private set; } = string.Empty;
    public Email Email { get; private set; } = null!;
    public string? Telefone { get; private set; }

    /// <summary>Identificador único da conta Google (sub do token OIDC). Nulo até o login via Google ser implementado.</summary>
    public string? GoogleId { get; private set; }

    protected Cliente()
    {
    }

    private Cliente(string nome, Email email, string? telefone, string? googleId)
    {
        Nome = nome;
        Email = email;
        Telefone = telefone;
        GoogleId = googleId;
    }

    public static Cliente Criar(string nome, string email, string? telefone = null, string? googleId = null)
    {
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(nome), "O nome do cliente é obrigatório.");
        DomainExceptionValidation.Quando(nome.Trim().Length > TamanhoMaximoNome,
            $"O nome não pode ter mais de {TamanhoMaximoNome} caracteres.");
        DomainExceptionValidation.Quando(telefone?.Length > TamanhoMaximoTelefone,
            $"O telefone não pode ter mais de {TamanhoMaximoTelefone} caracteres.");
        DomainExceptionValidation.Quando(googleId?.Length > TamanhoMaximoGoogleId,
            $"O identificador do Google não pode ter mais de {TamanhoMaximoGoogleId} caracteres.");

        return new Cliente(nome.Trim(), Email.Criar(email), telefone?.Trim(), googleId?.Trim());
    }

    public void VincularContaGoogle(string googleId)
    {
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(googleId), "O identificador do Google é obrigatório.");
        GoogleId = googleId.Trim();
        MarcarComoAtualizada();
    }

    public void AtualizarDadosContato(string nome, string? telefone)
    {
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(nome), "O nome do cliente é obrigatório.");
        Nome = nome.Trim();
        Telefone = telefone?.Trim();
        MarcarComoAtualizada();
    }
}
