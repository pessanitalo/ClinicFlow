using ClinicFlow.Domain.ContasRecebimento.Entities;
using ClinicFlow.Domain.ContasRecebimento.Enums;
using ClinicFlow.Domain.ContasRecebimento.Services;
using FluentAssertions;

namespace ClinicFlow.Domain.Tests.ContasRecebimento;

public class ContaRecebimentoDomainServiceTests
{
    private readonly ContaRecebimentoDomainService _servico = new();
    private static readonly Guid ClinicaId = Guid.NewGuid();

    private static ContaRecebimento CriarConta(bool principal = false, bool ativa = true)
    {
        var conta = ContaRecebimento.Criar(ClinicaId, "Conta de teste", ProvedorPagamento.Asaas, "chave@pix.example.com", principal);
        if (!ativa) conta.Inativar();
        return conta;
    }

    [Fact]
    public void DeveDefinirContaComoPrincipalERemoverStatusDeQualquerOutraQueJaEraPrincipal()
    {
        var contaAntigaPrincipal = CriarConta(principal: true);
        var novaContaPrincipal = CriarConta();

        var resultado = _servico.DefinirComoPrincipal([contaAntigaPrincipal, novaContaPrincipal], novaContaPrincipal.Id);

        resultado.Sucesso.Should().BeTrue();
        novaContaPrincipal.Principal.Should().BeTrue();
        contaAntigaPrincipal.Principal.Should().BeFalse();
    }

    [Fact]
    public void DeveFalharAoTentarDefinirContaInativaComoPrincipal()
    {
        var contaInativa = CriarConta(ativa: false);

        var resultado = _servico.DefinirComoPrincipal([contaInativa], contaInativa.Id);

        resultado.Falhou.Should().BeTrue();
        contaInativa.Principal.Should().BeFalse();
    }

    [Fact]
    public void DeveFalharQuandoContaNaoPertenceAListaFornecida()
    {
        // Simula o isolamento entre clínicas (RN05): a Application sempre passa apenas as contas
        // da clínica atual — uma conta de outra clínica nunca deve fazer parte dessa lista, e mesmo
        // que seu Id seja informado por engano, o serviço de domínio não a promove.
        var contaDeOutraClinica = ContaRecebimento.Criar(Guid.NewGuid(), "Conta de outra clínica", ProvedorPagamento.MercadoPago, "outra@pix.example.com", principal: false);
        var contasDaClinicaAtual = new[] { CriarConta() };

        var resultado = _servico.DefinirComoPrincipal(contasDaClinicaAtual, contaDeOutraClinica.Id);

        resultado.Falhou.Should().BeTrue();
        contaDeOutraClinica.Principal.Should().BeFalse();
    }

    [Fact]
    public void NaoDeveAlterarNadaQuandoAContaJaEraAUnicaPrincipal()
    {
        var conta = CriarConta(principal: true);

        var resultado = _servico.DefinirComoPrincipal([conta], conta.Id);

        resultado.Sucesso.Should().BeTrue();
        conta.Principal.Should().BeTrue();
    }
}
