using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ContasRecebimento.Enums;
using ClinicFlow.Domain.Pagamentos.Enums;
using ClinicFlow.Domain.Validation;

namespace ClinicFlow.Domain.Pagamentos.Entities;

/// <summary>
/// Cobrança Pix gerada para um agendamento (Fase 4). Registra qual provedor foi efetivamente
/// utilizado (principal ou backup) para fins de auditoria (RF21).
/// </summary>
public class Pagamento : EntidadeBase
{
    public const int TamanhoMaximoQrCode = 4000;
    public const int TamanhoMaximoReferenciaExterna = 100;

    public Guid AgendamentoId { get; private set; }
    public ProvedorPagamento Provedor { get; private set; }
    public StatusPagamento Status { get; private set; }
    public decimal Valor { get; private set; }
    public string QrCode { get; private set; } = string.Empty;
    public string ReferenciaExterna { get; private set; } = string.Empty;
    public DateTime? ConfirmadoEmUtc { get; private set; }

    protected Pagamento()
    {
    }

    private Pagamento(Guid agendamentoId, ProvedorPagamento provedor, decimal valor, string qrCode, string referenciaExterna)
    {
        AgendamentoId = agendamentoId;
        Provedor = provedor;
        Valor = valor;
        QrCode = qrCode;
        ReferenciaExterna = referenciaExterna;
        Status = StatusPagamento.Pendente;
    }

    public static Pagamento CriarCobrancaPendente(
        Guid agendamentoId, ProvedorPagamento provedor, decimal valor, string qrCode, string referenciaExterna)
    {
        DomainExceptionValidation.Quando(agendamentoId == Guid.Empty, "O pagamento precisa estar vinculado a um agendamento.");
        DomainExceptionValidation.Quando(valor <= 0, "O valor do pagamento deve ser maior que zero.");
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(qrCode), "O QR Code é obrigatório.");
        DomainExceptionValidation.Quando(qrCode.Length > TamanhoMaximoQrCode,
            $"O QR Code não pode ter mais de {TamanhoMaximoQrCode} caracteres.");
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(referenciaExterna), "A referência externa é obrigatória.");
        DomainExceptionValidation.Quando(referenciaExterna.Length > TamanhoMaximoReferenciaExterna,
            $"A referência externa não pode ter mais de {TamanhoMaximoReferenciaExterna} caracteres.");

        return new Pagamento(agendamentoId, provedor, valor, qrCode, referenciaExterna);
    }

    public void Confirmar()
    {
        DomainExceptionValidation.Quando(Status != StatusPagamento.Pendente, "Só é possível confirmar um pagamento pendente.");
        Status = StatusPagamento.Confirmado;
        ConfirmadoEmUtc = DateTime.UtcNow;
        MarcarComoAtualizada();
    }

    public void Expirar()
    {
        DomainExceptionValidation.Quando(Status != StatusPagamento.Pendente, "Só é possível expirar um pagamento pendente.");
        Status = StatusPagamento.Expirado;
        MarcarComoAtualizada();
    }

    public void MarcarComoFalho()
    {
        DomainExceptionValidation.Quando(Status != StatusPagamento.Pendente, "Só é possível marcar como falho um pagamento pendente.");
        Status = StatusPagamento.Falhou;
        MarcarComoAtualizada();
    }

    /// <summary>
    /// Não existe reembolso/extorno no sistema (RN07/RF38) — este método é intencionalmente inexistente.
    /// Qualquer alteração pós-confirmação deve ocorrer via remarcação do agendamento, não do pagamento.
    /// </summary>
    public bool FoiConfirmado => Status == StatusPagamento.Confirmado;
}
