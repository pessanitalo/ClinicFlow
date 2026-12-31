using ClinicFlow.Domain.Agendamentos.Entities;
using ClinicFlow.Domain.Agendamentos.Services;
using ClinicFlow.Domain.ConfiguracoesAtendimento.Entities;
using FluentAssertions;

namespace ClinicFlow.Domain.Tests.Agendamentos;

public class GeradorDeSlotsServiceTests
{
    private readonly GeradorDeSlotsService _servico = new();
    private static readonly Guid ClinicaId = Guid.NewGuid();
    private static readonly DateOnly Data = new(2026, 1, 5); // segunda-feira

    private static ConfiguracaoAtendimento ConfiguracaoPadrao(TimeOnly? pausaInicio = null, TimeOnly? pausaFim = null) =>
        ConfiguracaoAtendimento.Criar(
            ClinicaId, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0),
            duracaoSlotMinutos: 60, pausaInicio, pausaFim);

    [Fact]
    public void DeveGerarSlotsSequenciaisCobrindoTodoOPeriodoDeAtendimento()
    {
        var slots = _servico.GerarSlotsDisponiveis(Data, ConfiguracaoPadrao(), duracaoServicoMinutos: null, []);

        slots.Should().HaveCount(3);
        slots[0].InicioUtc.Should().Be(Data.ToDateTime(new TimeOnly(9, 0), DateTimeKind.Utc));
        slots[2].FimUtc.Should().Be(Data.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc));
    }

    [Fact]
    public void DeveRetornarListaVaziaQuandoNaoHaConfiguracaoParaODia()
    {
        var slots = _servico.GerarSlotsDisponiveis(Data, configuracaoDoDia: null, duracaoServicoMinutos: null, []);

        slots.Should().BeEmpty();
    }

    [Fact]
    public void DeveRetornarListaVaziaQuandoConfiguracaoEstaInativa()
    {
        var configuracao = ConfiguracaoPadrao();
        configuracao.Inativar();

        var slots = _servico.GerarSlotsDisponiveis(Data, configuracao, duracaoServicoMinutos: null, []);

        slots.Should().BeEmpty();
    }

    [Fact]
    public void DeveUsarDuracaoDoServicoQuandoInformadaAoInvesDaDuracaoPadraoDoSlot()
    {
        // Configuração padrão tem slots de 60 min (9h-12h = 3 slots), mas o serviço dura 30 min (6 slots).
        var slots = _servico.GerarSlotsDisponiveis(Data, ConfiguracaoPadrao(), duracaoServicoMinutos: 30, []);

        slots.Should().HaveCount(6);
    }

    [Fact]
    public void DeveExcluirSlotsQueSobrepoemOHorarioDePausa()
    {
        // 9h-19h com slots de 1h e pausa de 12h às 13h -> exclui o slot das 12h.
        var configuracao = ConfiguracaoAtendimento.Criar(
            ClinicaId, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(14, 0),
            duracaoSlotMinutos: 60, new TimeOnly(12, 0), new TimeOnly(13, 0));

        var slots = _servico.GerarSlotsDisponiveis(Data, configuracao, duracaoServicoMinutos: null, []);

        slots.Should().NotContain(s => s.InicioUtc.Hour == 12);
        slots.Should().HaveCount(4); // 9h,10h,11h,13h
    }

    [Fact]
    public void DeveExcluirSlotsQueConflitamComAgendamentoPendenteOuConfirmado()
    {
        var inicioOcupado = Data.ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc);
        var fimOcupado = Data.ToDateTime(new TimeOnly(11, 0), DateTimeKind.Utc);

        var agendamentoPendente = Agendamento.CriarReservaPendente(
            ClinicaId, Guid.NewGuid(), Guid.NewGuid(), inicioOcupado, fimOcupado, TimeSpan.FromMinutes(15));

        var slots = _servico.GerarSlotsDisponiveis(Data, ConfiguracaoPadrao(), duracaoServicoMinutos: null, [agendamentoPendente]);

        slots.Should().NotContain(s => s.InicioUtc == inicioOcupado);
        slots.Should().HaveCount(2);
    }

    [Fact]
    public void NaoDeveConsiderarAgendamentoExpiradoOuCanceladoComoOcupandoHorario()
    {
        var inicio = Data.ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc);
        var fim = Data.ToDateTime(new TimeOnly(11, 0), DateTimeKind.Utc);

        var expirado = Agendamento.CriarReservaPendente(ClinicaId, Guid.NewGuid(), Guid.NewGuid(), inicio, fim, TimeSpan.FromMinutes(15));
        expirado.Expirar();

        var cancelado = Agendamento.CriarReservaPendente(ClinicaId, Guid.NewGuid(), Guid.NewGuid(), inicio, fim, TimeSpan.FromMinutes(15));
        cancelado.Cancelar();

        var slots = _servico.GerarSlotsDisponiveis(Data, ConfiguracaoPadrao(), duracaoServicoMinutos: null, [expirado, cancelado]);

        slots.Should().Contain(s => s.InicioUtc == inicio);
        slots.Should().HaveCount(3);
    }
}
