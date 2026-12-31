using ClinicFlow.Domain.ContasRecebimento.Entities;

namespace ClinicFlow.Application.ContasRecebimento.DTOs;

public static class ContaRecebimentoDtoMapper
{
    public static ContaRecebimentoDto ParaDto(this ContaRecebimento conta) => new(
        conta.Id, conta.Descricao, conta.Provedor, conta.ChavePix.Valor, conta.Principal, conta.Ativo);
}
