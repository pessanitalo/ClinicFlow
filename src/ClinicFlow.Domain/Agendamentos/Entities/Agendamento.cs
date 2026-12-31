using ClinicFlow.Domain.Agendamentos.Enums;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.Validation;

namespace ClinicFlow.Domain.Agendamentos.Entities;

/// <summary>
/// Reserva de um horário de atendimento (Fase 3/4). Modelado já na Fase 1 para permitir o
/// mapeamento completo do banco e o cálculo de slots disponíveis considerando ocupações existentes.
/// </summary>
public class Agendamento : EntidadeBase
{
    public Guid ClinicaId { get; private set; }
    public Guid ServicoId { get; private set; }
    public Guid ClienteId { get; private set; }
    public DateTime DataHoraInicioUtc { get; private set; }
    public DateTime DataHoraFimUtc { get; private set; }
    public StatusAgendamento Status { get; private set; }

    /// <summary>Momento em que a reserva pendente expira caso o pagamento não seja confirmado (RF17).</summary>
    public DateTime? ExpiraEmUtc { get; private set; }

    protected Agendamento()
    {
    }

    private Agendamento(Guid clinicaId, Guid servicoId, Guid clienteId, DateTime inicioUtc, DateTime fimUtc, DateTime expiraEmUtc)
    {
        ClinicaId = clinicaId;
        ServicoId = servicoId;
        ClienteId = clienteId;
        DataHoraInicioUtc = inicioUtc;
        DataHoraFimUtc = fimUtc;
        Status = StatusAgendamento.Pendente;
        ExpiraEmUtc = expiraEmUtc;
    }

    public static Agendamento CriarReservaPendente(
        Guid clinicaId, Guid servicoId, Guid clienteId, DateTime inicioUtc, DateTime fimUtc, TimeSpan prazoExpiracao)
    {
        DomainExceptionValidation.Quando(clinicaId == Guid.Empty, "O agendamento precisa estar vinculado a uma clínica.");
        DomainExceptionValidation.Quando(servicoId == Guid.Empty, "O agendamento precisa referenciar um serviço.");
        DomainExceptionValidation.Quando(clienteId == Guid.Empty, "O agendamento precisa referenciar um cliente.");
        DomainExceptionValidation.Quando(fimUtc <= inicioUtc, "O horário de término deve ser após o horário de início.");
        DomainExceptionValidation.Quando(prazoExpiracao <= TimeSpan.Zero, "O prazo de expiração deve ser maior que zero.");

        return new Agendamento(clinicaId, servicoId, clienteId, inicioUtc, fimUtc, DateTime.UtcNow.Add(prazoExpiracao));
    }

    public void Confirmar()
    {
        DomainExceptionValidation.Quando(Status != StatusAgendamento.Pendente,
            "Só é possível confirmar um agendamento que esteja pendente.");

        Status = StatusAgendamento.Confirmado;
        ExpiraEmUtc = null;
        MarcarComoAtualizada();
    }

    public void Expirar()
    {
        DomainExceptionValidation.Quando(Status != StatusAgendamento.Pendente,
            "Só é possível expirar um agendamento que esteja pendente.");

        Status = StatusAgendamento.Expirado;
        MarcarComoAtualizada();
    }

    /// <summary>Cancelamento só é permitido enquanto pendente — após confirmado, a única ação é remarcar (RN06).</summary>
    public void Cancelar()
    {
        DomainExceptionValidation.Quando(Status == StatusAgendamento.Confirmado,
            "Agendamentos com pagamento confirmado não podem ser cancelados. Utilize a remarcação.");
        DomainExceptionValidation.Quando(Status != StatusAgendamento.Pendente,
            "Só é possível cancelar um agendamento que esteja pendente.");

        Status = StatusAgendamento.Cancelado;
        MarcarComoAtualizada();
    }

    /// <summary>Marca este agendamento como remarcado (RF39) — o novo horário é representado por um novo registro.</summary>
    public void MarcarComoRemarcado()
    {
        DomainExceptionValidation.Quando(Status != StatusAgendamento.Confirmado,
            "Só é possível remarcar um agendamento confirmado.");

        Status = StatusAgendamento.Remarcado;
        MarcarComoAtualizada();
    }

    public bool OcupaHorario => Status is StatusAgendamento.Pendente or StatusAgendamento.Confirmado;
}
