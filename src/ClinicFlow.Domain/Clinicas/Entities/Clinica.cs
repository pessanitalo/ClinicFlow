using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ValueObjects;
using ClinicFlow.Domain.Validation;

namespace ClinicFlow.Domain.Clinicas.Entities;

/// <summary>
/// Representa uma clínica cadastrada no sistema (tenant). Cada clínica isola seus próprios
/// serviços, horários, contas de recebimento e agendamentos (RN05).
/// </summary>
public class Clinica : EntidadeBase
{
    public const int TamanhoMaximoNome = 150;
    public const int TamanhoMaximoTelefone = 20;
    public const int TamanhoMaximoEndereco = 250;
    public const int TamanhoMaximoLogoUrl = 500;

    public string Nome { get; private set; } = string.Empty;
    public Cnpj Cnpj { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public string Telefone { get; private set; } = string.Empty;
    public string? Endereco { get; private set; }
    public string? LogoUrl { get; private set; }
    public bool Ativa { get; private set; } = true;

    protected Clinica()
    {
        // Construtor exigido pelo EF Core.
    }

    private Clinica(string nome, Cnpj cnpj, Email email, string telefone, string? endereco, string? logoUrl)
    {
        Nome = nome;
        Cnpj = cnpj;
        Email = email;
        Telefone = telefone;
        Endereco = endereco;
        LogoUrl = logoUrl;
        Ativa = true;
    }

    public static Clinica Criar(string nome, string cnpj, string email, string telefone, string? endereco = null, string? logoUrl = null)
    {
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(nome), "O nome da clínica é obrigatório.");
        DomainExceptionValidation.Quando(nome.Trim().Length > TamanhoMaximoNome,
            $"O nome da clínica não pode ter mais de {TamanhoMaximoNome} caracteres.");
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(telefone), "O telefone da clínica é obrigatório.");
        DomainExceptionValidation.Quando(telefone.Trim().Length > TamanhoMaximoTelefone,
            $"O telefone não pode ter mais de {TamanhoMaximoTelefone} caracteres.");
        DomainExceptionValidation.Quando(endereco?.Length > TamanhoMaximoEndereco,
            $"O endereço não pode ter mais de {TamanhoMaximoEndereco} caracteres.");
        DomainExceptionValidation.Quando(logoUrl?.Length > TamanhoMaximoLogoUrl,
            $"A URL do logo não pode ter mais de {TamanhoMaximoLogoUrl} caracteres.");

        return new Clinica(nome.Trim(), Cnpj.Criar(cnpj), Email.Criar(email), telefone.Trim(), endereco?.Trim(), logoUrl?.Trim());
    }

    public void AtualizarDadosCadastrais(string nome, string telefone, string? endereco, string? logoUrl)
    {
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(nome), "O nome da clínica é obrigatório.");
        DomainExceptionValidation.Quando(nome.Trim().Length > TamanhoMaximoNome,
            $"O nome da clínica não pode ter mais de {TamanhoMaximoNome} caracteres.");
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(telefone), "O telefone da clínica é obrigatório.");

        Nome = nome.Trim();
        Telefone = telefone.Trim();
        Endereco = endereco?.Trim();
        LogoUrl = logoUrl?.Trim();
        MarcarComoAtualizada();
    }

    public void Ativar()
    {
        Ativa = true;
        MarcarComoAtualizada();
    }

    public void Inativar()
    {
        Ativa = false;
        MarcarComoAtualizada();
    }
}
