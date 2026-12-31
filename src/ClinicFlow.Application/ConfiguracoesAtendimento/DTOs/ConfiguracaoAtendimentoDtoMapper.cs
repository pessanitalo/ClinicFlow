using ClinicFlow.Domain.ConfiguracoesAtendimento.Entities;

namespace ClinicFlow.Application.ConfiguracoesAtendimento.DTOs;

public static class ConfiguracaoAtendimentoDtoMapper
{
    public static ConfiguracaoAtendimentoDto ParaDto(this ConfiguracaoAtendimento configuracao) => new(
        configuracao.Id,
        configuracao.DiaSemana,
        configuracao.HoraInicio,
        configuracao.HoraFim,
        configuracao.DuracaoSlotMinutos,
        configuracao.PausaInicio,
        configuracao.PausaFim,
        configuracao.Ativo);
}
