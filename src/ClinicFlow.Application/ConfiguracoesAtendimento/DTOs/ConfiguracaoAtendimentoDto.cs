namespace ClinicFlow.Application.ConfiguracoesAtendimento.DTOs;

public record ConfiguracaoAtendimentoDto(
    Guid Id,
    DayOfWeek DiaSemana,
    TimeOnly HoraInicio,
    TimeOnly HoraFim,
    int DuracaoSlotMinutos,
    TimeOnly? PausaInicio,
    TimeOnly? PausaFim,
    bool Ativo);
