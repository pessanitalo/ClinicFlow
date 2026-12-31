namespace ClinicFlow.Application.ConfiguracoesAtendimento.DTOs;

/// <summary>
/// Cria ou atualiza (upsert) a configuração de atendimento de um dia da semana específico da clínica atual.
/// </summary>
public record DefinirConfiguracaoAtendimentoRequest(
    DayOfWeek DiaSemana,
    TimeOnly HoraInicio,
    TimeOnly HoraFim,
    int DuracaoSlotMinutos,
    TimeOnly? PausaInicio,
    TimeOnly? PausaFim);
