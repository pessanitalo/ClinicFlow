namespace ClinicFlow.Domain.ContasRecebimento.Enums;

/// <summary>
/// Provedores de pagamento Pix suportados pelo sistema (Fase 4). Modelado já na Fase 1
/// pois a conta de recebimento e o pagamento precisam referenciar o provedor desde o início.
/// </summary>
public enum ProvedorPagamento
{
    Asaas = 1,
    MercadoPago = 2,
}
