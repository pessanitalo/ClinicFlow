namespace ClinicFlow.Application.Servicos.DTOs;

/// <summary>ClinicaId não faz parte da requisição — é resolvido a partir de <see cref="Common.IClinicaContext"/> (RN05).</summary>
public record CriarServicoRequest(string Nome, string? Descricao, decimal Valor, int? DuracaoMinutos);
