using ClinicFlow.Application.Servicos.DTOs;
using ClinicFlow.Domain.Common;

namespace ClinicFlow.Application.Servicos.UseCases;

public interface ICriarServicoUseCase
{
    Task<Result<ServicoDto>> ExecutarAsync(CriarServicoRequest request, CancellationToken cancellationToken = default);
}
