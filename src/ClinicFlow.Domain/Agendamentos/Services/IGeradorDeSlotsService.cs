using ClinicFlow.Domain.Agendamentos.Entities;
using ClinicFlow.Domain.ConfiguracoesAtendimento.Entities;

namespace ClinicFlow.Domain.Agendamentos.Services;

/// <summary>
/// Calcula os horários (slots) disponíveis para agendamento em uma data, a partir da configuração
/// de atendimento da clínica, da duração do serviço e dos agendamentos que já ocupam horários (RF08/RN02).
/// Pura lógica de domínio — não acessa banco de dados ou Google Agenda (isso é orquestrado na Application/Fase 3).
/// </summary>
public interface IGeradorDeSlotsService
{
    /// <summary>
    /// Gera os slots livres para a <paramref name="data"/> informada.
    /// </summary>
    /// <param name="configuracaoDoDia">Configuração de atendimento da clínica para o dia da semana de <paramref name="data"/>. Nulo se a clínica não atende nesse dia.</param>
    /// <param name="duracaoServicoMinutos">Duração do serviço selecionado; quando nulo, usa a duração padrão do slot da configuração.</param>
    /// <param name="agendamentosExistentes">Agendamentos que já ocupam horário (Pendente/Confirmado) nessa clínica, nessa data.</param>
    IReadOnlyList<SlotDisponivel> GerarSlotsDisponiveis(
        DateOnly data,
        ConfiguracaoAtendimento? configuracaoDoDia,
        int? duracaoServicoMinutos,
        IReadOnlyCollection<Agendamento> agendamentosExistentes);
}
