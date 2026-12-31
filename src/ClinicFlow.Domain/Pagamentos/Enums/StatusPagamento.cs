namespace ClinicFlow.Domain.Pagamentos.Enums;

/// <summary>
/// Status possíveis de um pagamento Pix (RF22).
/// </summary>
public enum StatusPagamento
{
    Pendente = 1,
    Confirmado = 2,
    Expirado = 3,
    Falhou = 4,
}
