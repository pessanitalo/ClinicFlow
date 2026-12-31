namespace ClinicFlow.Domain.Agendamentos.Services;

/// <summary>Um intervalo de horário candidato a agendamento, já livre de conflitos.</summary>
public sealed record SlotDisponivel(DateTime InicioUtc, DateTime FimUtc);
