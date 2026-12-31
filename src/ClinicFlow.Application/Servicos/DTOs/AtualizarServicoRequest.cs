namespace ClinicFlow.Application.Servicos.DTOs;

public record AtualizarServicoRequest(Guid Id, string Nome, string? Descricao, decimal Valor, int? DuracaoMinutos);
