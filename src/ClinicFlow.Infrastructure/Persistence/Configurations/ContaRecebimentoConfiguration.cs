using ClinicFlow.Domain.Clinicas.Entities;
using ClinicFlow.Domain.ContasRecebimento.Entities;
using ClinicFlow.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Persistence.Configurations;

public class ContaRecebimentoConfiguration : IEntityTypeConfiguration<ContaRecebimento>
{
    public void Configure(EntityTypeBuilder<ContaRecebimento> builder)
    {
        builder.ToTable("ContasRecebimento");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.Property(c => c.ClinicaId)
            .IsRequired();

        builder.Property(c => c.Descricao)
            .HasMaxLength(ContaRecebimento.TamanhoMaximoDescricao)
            .IsRequired();

        builder.Property(c => c.Provedor)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.ChavePix)
            .HasConversion(chave => chave.Valor, valor => ChavePix.Criar(valor))
            .HasColumnName("ChavePix")
            .HasMaxLength(ChavePix.TamanhoMaximo)
            .IsRequired();

        builder.Property(c => c.Principal)
            .IsRequired();

        builder.Property(c => c.Ativo)
            .IsRequired();

        builder.Property(c => c.DataCriacaoUtc)
            .IsRequired();

        builder.Property(c => c.DataAtualizacaoUtc);

        builder.HasIndex(c => c.ClinicaId);

        // Garante em nível de banco que só existe uma conta principal por clínica (RF24),
        // complementando a regra já validada em ContaRecebimentoDomainService.
        builder.HasIndex(c => new { c.ClinicaId, c.Principal })
            .IsUnique()
            .HasFilter("\"Principal\" = true");

        builder.HasOne<Clinica>()
            .WithMany()
            .HasForeignKey(c => c.ClinicaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
