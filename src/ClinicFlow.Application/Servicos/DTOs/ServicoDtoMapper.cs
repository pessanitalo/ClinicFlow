using ClinicFlow.Domain.Servicos.Entities;

namespace ClinicFlow.Application.Servicos.DTOs;

public static class ServicoDtoMapper
{
    public static ServicoDto ParaDto(this Servico servico) =>
        new(servico.Id, servico.Nome, servico.Descricao, servico.Valor, servico.DuracaoMinutos, servico.Ativo);
}
