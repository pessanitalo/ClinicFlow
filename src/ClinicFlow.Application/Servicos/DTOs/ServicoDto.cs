namespace ClinicFlow.Application.Servicos.DTOs;

public record ServicoDto(
    Guid Id,
    string Nome,
    string? Descricao,
    decimal Valor,
    int? DuracaoMinutos,
    bool Ativo);
