using ClinicFlow.Domain.Agendamentos.Entities;
using ClinicFlow.Domain.ConfiguracoesAtendimento.Entities;

namespace ClinicFlow.Domain.Agendamentos.Services;

public class GeradorDeSlotsService : IGeradorDeSlotsService
{
    public IReadOnlyList<SlotDisponivel> GerarSlotsDisponiveis(
        DateOnly data,
        ConfiguracaoAtendimento? configuracaoDoDia,
        int? duracaoServicoMinutos,
        IReadOnlyCollection<Agendamento> agendamentosExistentes)
    {
        if (configuracaoDoDia is null || !configuracaoDoDia.Ativo)
            return [];

        var duracaoSlot = duracaoServicoMinutos ?? configuracaoDoDia.DuracaoSlotMinutos;

        if (duracaoSlot <= 0)
            return [];

        var ocupados = agendamentosExistentes
            .Where(a => a.OcupaHorario)
            .Select(a => (Inicio: a.DataHoraInicioUtc, Fim: a.DataHoraFimUtc))
            .ToList();

        var slots = new List<SlotDisponivel>();
        var inicioDoDia = data.ToDateTime(configuracaoDoDia.HoraInicio, DateTimeKind.Utc);
        var fimDoDia = data.ToDateTime(configuracaoDoDia.HoraFim, DateTimeKind.Utc);
        var duracao = TimeSpan.FromMinutes(duracaoSlot);

        var pausaInicio = configuracaoDoDia.PausaInicio.HasValue
            ? data.ToDateTime(configuracaoDoDia.PausaInicio.Value, DateTimeKind.Utc)
            : (DateTime?)null;
        var pausaFim = configuracaoDoDia.PausaFim.HasValue
            ? data.ToDateTime(configuracaoDoDia.PausaFim.Value, DateTimeKind.Utc)
            : (DateTime?)null;

        for (var inicioSlot = inicioDoDia; inicioSlot + duracao <= fimDoDia; inicioSlot += duracao)
        {
            var fimSlot = inicioSlot + duracao;

            if (SobrepoeIntervaloDePausa(inicioSlot, fimSlot, pausaInicio, pausaFim))
                continue;

            if (ocupados.Any(o => Sobrepoe(inicioSlot, fimSlot, o.Inicio, o.Fim)))
                continue;

            slots.Add(new SlotDisponivel(inicioSlot, fimSlot));
        }

        return slots;
    }

    private static bool SobrepoeIntervaloDePausa(DateTime inicioSlot, DateTime fimSlot, DateTime? pausaInicio, DateTime? pausaFim)
    {
        if (pausaInicio is null || pausaFim is null)
            return false;

        return Sobrepoe(inicioSlot, fimSlot, pausaInicio.Value, pausaFim.Value);
    }

    private static bool Sobrepoe(DateTime inicioA, DateTime fimA, DateTime inicioB, DateTime fimB) =>
        inicioA < fimB && inicioB < fimA;
}
