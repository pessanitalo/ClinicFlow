using ClinicFlow.Domain.Common;

namespace ClinicFlow.Application.Servicos.UseCases;

public interface IAtivarInativarServicoUseCase
{
    /// <summary>Ativa ou inativa um serviço (RF05) sem excluí-lo, preservando o histórico de agendamentos.</summary>
    Task<Result> ExecutarAsync(Guid servicoId, bool ativar, CancellationToken cancellationToken = default);
}
