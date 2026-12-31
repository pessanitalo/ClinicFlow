using ClinicFlow.Domain.Servicos.Entities;
using ClinicFlow.Domain.Validation;
using FluentAssertions;

namespace ClinicFlow.Domain.Tests.Servicos;

public class ServicoTests
{
    private static readonly Guid ClinicaId = Guid.NewGuid();

    [Fact]
    public void DeveCriarServicoValidoComoAtivo()
    {
        var servico = Servico.Criar(ClinicaId, "Consulta", "Descrição", 100m, 30);

        servico.Ativo.Should().BeTrue();
        servico.ClinicaId.Should().Be(ClinicaId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void DeveLancarExcecaoAoCriarServicoComValorInvalido(decimal valor)
    {
        var acao = () => Servico.Criar(ClinicaId, "Consulta", null, valor, null);

        acao.Should().Throw<DomainExceptionValidation>();
    }

    [Fact]
    public void DeveLancarExcecaoAoCriarServicoSemClinica()
    {
        var acao = () => Servico.Criar(Guid.Empty, "Consulta", null, 100m, null);

        acao.Should().Throw<DomainExceptionValidation>();
    }

    [Fact]
    public void InativarDeveMudarStatusSemAlterarOutrosDados()
    {
        var servico = Servico.Criar(ClinicaId, "Consulta", "Descrição", 100m, 30);

        servico.Inativar();

        servico.Ativo.Should().BeFalse();
        servico.Nome.Should().Be("Consulta");
    }

    [Fact]
    public void AtivarDeveReverterInativacao()
    {
        var servico = Servico.Criar(ClinicaId, "Consulta", null, 100m, null);
        servico.Inativar();

        servico.Ativar();

        servico.Ativo.Should().BeTrue();
    }
}
