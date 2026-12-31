using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.Validation;

namespace ClinicFlow.Domain.ConfiguracoesAtendimento.Entities;

/// <summary>
/// Configuração de atendimento de uma clínica para um dia da semana específico (RF07/RF08).
/// Uma clínica possui, no máximo, um registro por <see cref="DayOfWeek"/>.
/// </summary>
public class ConfiguracaoAtendimento : EntidadeBase
{
    public Guid ClinicaId { get; private set; }
    public DayOfWeek DiaSemana { get; private set; }
    public TimeOnly HoraInicio { get; private set; }
    public TimeOnly HoraFim { get; private set; }

    /// <summary>Duração padrão de cada slot de atendimento, em minutos (ex.: 30, 60).</summary>
    public int DuracaoSlotMinutos { get; private set; }

    /// <summary>Início do intervalo de pausa (ex.: horário de almoço). Opcional.</summary>
    public TimeOnly? PausaInicio { get; private set; }

    /// <summary>Fim do intervalo de pausa. Opcional.</summary>
    public TimeOnly? PausaFim { get; private set; }

    public bool Ativo { get; private set; } = true;

    protected ConfiguracaoAtendimento()
    {
    }

    private ConfiguracaoAtendimento(
        Guid clinicaId,
        DayOfWeek diaSemana,
        TimeOnly horaInicio,
        TimeOnly horaFim,
        int duracaoSlotMinutos,
        TimeOnly? pausaInicio,
        TimeOnly? pausaFim)
    {
        ClinicaId = clinicaId;
        DiaSemana = diaSemana;
        HoraInicio = horaInicio;
        HoraFim = horaFim;
        DuracaoSlotMinutos = duracaoSlotMinutos;
        PausaInicio = pausaInicio;
        PausaFim = pausaFim;
        Ativo = true;
    }

    public static ConfiguracaoAtendimento Criar(
        Guid clinicaId,
        DayOfWeek diaSemana,
        TimeOnly horaInicio,
        TimeOnly horaFim,
        int duracaoSlotMinutos,
        TimeOnly? pausaInicio = null,
        TimeOnly? pausaFim = null)
    {
        Validar(clinicaId, horaInicio, horaFim, duracaoSlotMinutos, pausaInicio, pausaFim);

        return new ConfiguracaoAtendimento(clinicaId, diaSemana, horaInicio, horaFim, duracaoSlotMinutos, pausaInicio, pausaFim);
    }

    public void Atualizar(TimeOnly horaInicio, TimeOnly horaFim, int duracaoSlotMinutos, TimeOnly? pausaInicio, TimeOnly? pausaFim)
    {
        Validar(ClinicaId, horaInicio, horaFim, duracaoSlotMinutos, pausaInicio, pausaFim);

        HoraInicio = horaInicio;
        HoraFim = horaFim;
        DuracaoSlotMinutos = duracaoSlotMinutos;
        PausaInicio = pausaInicio;
        PausaFim = pausaFim;
        MarcarComoAtualizada();
    }

    public void Ativar()
    {
        Ativo = true;
        MarcarComoAtualizada();
    }

    public void Inativar()
    {
        Ativo = false;
        MarcarComoAtualizada();
    }

    private static void Validar(
        Guid clinicaId,
        TimeOnly horaInicio,
        TimeOnly horaFim,
        int duracaoSlotMinutos,
        TimeOnly? pausaInicio,
        TimeOnly? pausaFim)
    {
        DomainExceptionValidation.Quando(clinicaId == Guid.Empty, "A configuração precisa estar vinculada a uma clínica.");
        DomainExceptionValidation.Quando(horaFim <= horaInicio, "O horário de término deve ser após o horário de início.");
        DomainExceptionValidation.Quando(duracaoSlotMinutos <= 0, "A duração do slot deve ser maior que zero minutos.");

        var duracaoTotal = (horaFim.ToTimeSpan() - horaInicio.ToTimeSpan()).TotalMinutes;
        DomainExceptionValidation.Quando(
            duracaoSlotMinutos > duracaoTotal,
            "A duração do slot não pode ser maior que o período total de atendimento do dia.");

        var temPausaInicio = pausaInicio.HasValue;
        var temPausaFim = pausaFim.HasValue;

        DomainExceptionValidation.Quando(
            temPausaInicio != temPausaFim,
            "Ao configurar uma pausa, tanto o início quanto o fim devem ser informados.");

        if (temPausaInicio && temPausaFim)
        {
            DomainExceptionValidation.Quando(pausaFim <= pausaInicio, "O fim da pausa deve ser após o início da pausa.");
            DomainExceptionValidation.Quando(
                pausaInicio < horaInicio || pausaFim > horaFim,
                "O intervalo de pausa deve estar dentro do período de atendimento.");
        }
    }
}
