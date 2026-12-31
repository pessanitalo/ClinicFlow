using ClinicFlow.Domain.Agendamentos.Entities;
using ClinicFlow.Domain.Agendamentos.Enums;
using ClinicFlow.Domain.Validation;
using FluentAssertions;

namespace ClinicFlow.Domain.Tests.Agendamentos;

public class AgendamentoTests
{
    private static Agendamento CriarPendente() => Agendamento.CriarReservaPendente(
        Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
        DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(1).AddHours(1), TimeSpan.FromMinutes(15));

    [Fact]
    public void DeveCriarComoStatusPendenteEComExpiracaoDefinida()
    {
        var agendamento = CriarPendente();

        agendamento.Status.Should().Be(StatusAgendamento.Pendente);
        agendamento.ExpiraEmUtc.Should().NotBeNull();
        agendamento.OcupaHorario.Should().BeTrue();
    }

    [Fact]
    public void ConfirmarDeveMudarStatusEZerarExpiracao()
    {
        var agendamento = CriarPendente();

        agendamento.Confirmar();

        agendamento.Status.Should().Be(StatusAgendamento.Confirmado);
        agendamento.ExpiraEmUtc.Should().BeNull();
    }

    [Fact]
    public void NaoDevePermitirCancelarAgendamentoJaConfirmado()
    {
        // RN06/RF36: agendamento pago (confirmado) não pode ser cancelado, apenas remarcado.
        var agendamento = CriarPendente();
        agendamento.Confirmar();

        var acao = agendamento.Cancelar;

        acao.Should().Throw<DomainExceptionValidation>();
        agendamento.Status.Should().Be(StatusAgendamento.Confirmado);
    }

    [Fact]
    public void DevePermitirCancelarAgendamentoAindaPendente()
    {
        var agendamento = CriarPendente();

        agendamento.Cancelar();

        agendamento.Status.Should().Be(StatusAgendamento.Cancelado);
        agendamento.OcupaHorario.Should().BeFalse();
    }

    [Fact]
    public void NaoDevePermitirConfirmarAgendamentoQueNaoEstaPendente()
    {
        var agendamento = CriarPendente();
        agendamento.Cancelar();

        var acao = agendamento.Confirmar;

        acao.Should().Throw<DomainExceptionValidation>();
    }

    [Fact]
    public void SoDevePermitirRemarcarAgendamentoConfirmado()
    {
        var agendamento = CriarPendente();

        var acao = agendamento.MarcarComoRemarcado;

        acao.Should().Throw<DomainExceptionValidation>();

        agendamento.Confirmar();
        agendamento.MarcarComoRemarcado();

        agendamento.Status.Should().Be(StatusAgendamento.Remarcado);
    }
}
