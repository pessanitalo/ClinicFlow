using ClinicFlow.Domain.ContasRecebimento.Enums;

namespace ClinicFlow.Application.ContasRecebimento.DTOs;

public record ContaRecebimentoDto(
    Guid Id,
    string Descricao,
    ProvedorPagamento Provedor,
    string ChavePix,
    bool Principal,
    bool Ativo);
