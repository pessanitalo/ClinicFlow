using ClinicFlow.Domain.ContasRecebimento.Enums;

namespace ClinicFlow.Application.ContasRecebimento.DTOs;

public record AtualizarContaRecebimentoRequest(Guid Id, string Descricao, ProvedorPagamento Provedor, string ChavePix);
