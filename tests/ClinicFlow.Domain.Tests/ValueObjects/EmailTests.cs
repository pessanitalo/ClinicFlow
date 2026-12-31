using ClinicFlow.Domain.Validation;
using ClinicFlow.Domain.ValueObjects;
using FluentAssertions;

namespace ClinicFlow.Domain.Tests.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData("contato@clinica.com")]
    [InlineData("CONTATO@Clinica.COM.BR")]
    public void DeveCriarENormalizarParaMinusculas(string entrada)
    {
        var email = Email.Criar(entrada);

        email.Endereco.Should().Be(entrada.Trim().ToLowerInvariant());
    }

    [Theory]
    [InlineData("")]
    [InlineData("sem-arroba.com")]
    [InlineData("sem-dominio@")]
    [InlineData(null)]
    public void DeveLancarExcecaoParaEmailInvalido(string? entrada)
    {
        var acao = () => Email.Criar(entrada);

        acao.Should().Throw<DomainExceptionValidation>();
    }

    [Fact]
    public void DoisEmailsComOMesmoEnderecoDevemSerIguais()
    {
        var email1 = Email.Criar("teste@clinica.com");
        var email2 = Email.Criar("TESTE@clinica.com");

        email1.Should().Be(email2);
    }
}
