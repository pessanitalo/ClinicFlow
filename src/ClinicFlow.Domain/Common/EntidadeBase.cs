namespace ClinicFlow.Domain.Common;

/// <summary>
/// Base para todas as entidades do domínio. Centraliza identidade e metadados de auditoria simples.
/// </summary>
public abstract class EntidadeBase
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    public DateTime DataCriacaoUtc { get; protected set; } = DateTime.UtcNow;

    public DateTime? DataAtualizacaoUtc { get; protected set; }

    protected void MarcarComoAtualizada() => DataAtualizacaoUtc = DateTime.UtcNow;

    public override bool Equals(object? obj)
    {
        if (obj is not EntidadeBase outra) return false;
        if (ReferenceEquals(this, outra)) return true;
        if (GetType() != outra.GetType()) return false;
        return Id == outra.Id;
    }

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);
}
