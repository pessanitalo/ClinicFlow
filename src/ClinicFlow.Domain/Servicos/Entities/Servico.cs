using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.Validation;

namespace ClinicFlow.Domain.Servicos.Entities;

/// <summary>
/// Serviço prestado por uma clínica (RF03-RF06). Nunca é excluído — apenas ativado/inativado,
/// para preservar o histórico de agendamentos que já o referenciam.
/// </summary>
public class Servico : EntidadeBase
{
    public const int TamanhoMaximoNome = 120;
    public const int TamanhoMaximoDescricao = 1000;

    public Guid ClinicaId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public decimal Valor { get; private set; }

    /// <summary>
    /// Duração do atendimento, em minutos. Quando nulo, usa a duração padrão do slot
    /// configurada em <see cref="ConfiguracaoAtendimento.Entities.ConfiguracaoAtendimento"/> (RF03/RF09).
    /// </summary>
    public int? DuracaoMinutos { get; private set; }

    public bool Ativo { get; private set; } = true;

    protected Servico()
    {
    }

    private Servico(Guid clinicaId, string nome, string? descricao, decimal valor, int? duracaoMinutos)
    {
        ClinicaId = clinicaId;
        Nome = nome;
        Descricao = descricao;
        Valor = valor;
        DuracaoMinutos = duracaoMinutos;
        Ativo = true;
    }

    public static Servico Criar(Guid clinicaId, string nome, string? descricao, decimal valor, int? duracaoMinutos)
    {
        ValidarCampos(clinicaId, nome, descricao, valor, duracaoMinutos);

        return new Servico(clinicaId, nome.Trim(), descricao?.Trim(), valor, duracaoMinutos);
    }

    public void Atualizar(string nome, string? descricao, decimal valor, int? duracaoMinutos)
    {
        ValidarCampos(ClinicaId, nome, descricao, valor, duracaoMinutos);

        Nome = nome.Trim();
        Descricao = descricao?.Trim();
        Valor = valor;
        DuracaoMinutos = duracaoMinutos;
        MarcarComoAtualizada();
    }

    public void Ativar()
    {
        Ativo = true;
        MarcarComoAtualizada();
    }

    public void Inativar()
    {
        Ativo = false;
        MarcarComoAtualizada();
    }

    private static void ValidarCampos(Guid clinicaId, string nome, string? descricao, decimal valor, int? duracaoMinutos)
    {
        DomainExceptionValidation.Quando(clinicaId == Guid.Empty, "O serviço precisa estar vinculado a uma clínica.");
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(nome), "O nome do serviço é obrigatório.");
        DomainExceptionValidation.Quando(nome.Trim().Length > TamanhoMaximoNome,
            $"O nome do serviço não pode ter mais de {TamanhoMaximoNome} caracteres.");
        DomainExceptionValidation.Quando(descricao?.Length > TamanhoMaximoDescricao,
            $"A descrição não pode ter mais de {TamanhoMaximoDescricao} caracteres.");
        DomainExceptionValidation.Quando(valor <= 0, "O valor do serviço deve ser maior que zero.");
        DomainExceptionValidation.Quando(duracaoMinutos is <= 0, "A duração do serviço deve ser maior que zero minutos.");
    }
}
