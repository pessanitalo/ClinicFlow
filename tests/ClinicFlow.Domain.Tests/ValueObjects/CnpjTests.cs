using ClinicFlow.Domain.Validation;
using ClinicFlow.Domain.ValueObjects;
using FluentAssertions;

namespace ClinicFlow.Domain.Tests.ValueObjects;

public class CnpjTests
{
    [Fact]
    public void DeveRemoverMascaraEArmazenarApenasDigitos()
    {
        var cnpj = Cnpj.Criar("12.345.678/0001-90");

        cnpj.Numero.Should().Be("12345678000190");
    }

    [Theory]
    [InlineData("123")]
    [InlineData("123456780001900")]
    [InlineData("")]
    [InlineData(null)]
    public void DeveLancarExcecaoParaCnpjComQuantidadeDeDigitosInvalida(string? entrada)
    {
        var acao = () => Cnpj.Criar(entrada);

        acao.Should().Throw<DomainExceptionValidation>();
    }
}
