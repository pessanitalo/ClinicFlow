using ClinicFlow.Application.Servicos.DTOs;
using ClinicFlow.Domain.Common;

namespace ClinicFlow.Application.Servicos.UseCases;

public interface IAtualizarServicoUseCase
{
    Task<Result<ServicoDto>> ExecutarAsync(AtualizarServicoRequest request, CancellationToken cancellationToken = default);
}
