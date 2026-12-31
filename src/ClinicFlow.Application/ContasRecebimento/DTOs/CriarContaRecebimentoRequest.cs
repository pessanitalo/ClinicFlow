using ClinicFlow.Domain.ContasRecebimento.Enums;

namespace ClinicFlow.Application.ContasRecebimento.DTOs;

public record CriarContaRecebimentoRequest(string Descricao, ProvedorPagamento Provedor, string ChavePix, bool Principal);
