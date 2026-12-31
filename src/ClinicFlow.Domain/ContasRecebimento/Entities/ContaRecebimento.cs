using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ContasRecebimento.Enums;
using ClinicFlow.Domain.ValueObjects;
using ClinicFlow.Domain.Validation;

namespace ClinicFlow.Domain.ContasRecebimento.Entities;

/// <summary>
/// Conta/chave de recebimento Pix cadastrada por uma clínica (RF23-RF25).
/// A definição de qual conta é a principal entre várias é responsabilidade de
/// <see cref="Services.ContaRecebimentoDomainService"/>, pois depende do conjunto de contas da clínica.
/// </summary>
public class ContaRecebimento : EntidadeBase
{
    public const int TamanhoMaximoDescricao = 120;

    public Guid ClinicaId { get; private set; }
    public string Descricao { get; private set; } = string.Empty;
    public ProvedorPagamento Provedor { get; private set; }
    public ChavePix ChavePix { get; private set; } = null!;
    public bool Principal { get; private set; }
    public bool Ativo { get; private set; } = true;

    protected ContaRecebimento()
    {
    }

    private ContaRecebimento(Guid clinicaId, string descricao, ProvedorPagamento provedor, ChavePix chavePix, bool principal)
    {
        ClinicaId = clinicaId;
        Descricao = descricao;
        Provedor = provedor;
        ChavePix = chavePix;
        Principal = principal;
        Ativo = true;
    }

    public static ContaRecebimento Criar(Guid clinicaId, string descricao, ProvedorPagamento provedor, string chavePix, bool principal)
    {
        DomainExceptionValidation.Quando(clinicaId == Guid.Empty, "A conta precisa estar vinculada a uma clínica.");
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(descricao), "A descrição da conta é obrigatória.");
        DomainExceptionValidation.Quando(descricao.Trim().Length > TamanhoMaximoDescricao,
            $"A descrição não pode ter mais de {TamanhoMaximoDescricao} caracteres.");

        return new ContaRecebimento(clinicaId, descricao.Trim(), provedor, ChavePix.Criar(chavePix), principal);
    }

    public void Atualizar(string descricao, ProvedorPagamento provedor, string chavePix)
    {
        DomainExceptionValidation.Quando(string.IsNullOrWhiteSpace(descricao), "A descrição da conta é obrigatória.");
        DomainExceptionValidation.Quando(descricao.Trim().Length > TamanhoMaximoDescricao,
            $"A descrição não pode ter mais de {TamanhoMaximoDescricao} caracteres.");

        Descricao = descricao.Trim();
        Provedor = provedor;
        ChavePix = ChavePix.Criar(chavePix);
        MarcarComoAtualizada();
    }

    public void Ativar()
    {
        Ativo = true;
        MarcarComoAtualizada();
    }

    public void Inativar()
    {
        DomainExceptionValidation.Quando(Principal, "Não é possível inativar a conta principal. Defina outra conta como principal antes.");
        Ativo = false;
        MarcarComoAtualizada();
    }

    /// <summary>
    /// Uso interno de <see cref="Services.ContaRecebimentoDomainService"/> para alternar qual conta é a principal.
    /// </summary>
    internal void DefinirComoPrincipal()
    {
        DomainExceptionValidation.Quando(!Ativo, "Não é possível definir uma conta inativa como principal.");
        Principal = true;
        MarcarComoAtualizada();
    }

    internal void RemoverComoPrincipal()
    {
        Principal = false;
        MarcarComoAtualizada();
    }
}
