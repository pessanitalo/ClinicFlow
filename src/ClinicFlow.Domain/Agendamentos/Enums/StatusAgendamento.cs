namespace ClinicFlow.Domain.Agendamentos.Enums;

/// <summary>
/// Ciclo de vida de um agendamento (ver RN01, RN02, RN06 dos requisitos).
/// </summary>
public enum StatusAgendamento
{
    /// <summary>Horário reservado temporariamente, aguardando confirmação de pagamento.</summary>
    Pendente = 1,

    /// <summary>Pagamento confirmado — horário efetivado. Não pode mais ser cancelado (apenas remarcado).</summary>
    Confirmado = 2,

    /// <summary>Prazo de pagamento expirou sem confirmação — horário liberado automaticamente.</summary>
    Expirado = 3,

    /// <summary>Agendamento cancelado (só é permitido enquanto ainda está Pendente).</summary>
    Cancelado = 4,

    /// <summary>Agendamento confirmado que foi remarcado para outra data/horário (encerra este registro).</summary>
    Remarcado = 5,
}
