using ClinicFlow.Domain.Clinicas.Entities;
using ClinicFlow.Domain.Servicos.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Persistence.Configurations;

public class ServicoConfiguration : IEntityTypeConfiguration<Servico>
{
    public void Configure(EntityTypeBuilder<Servico> builder)
    {
        builder.ToTable("Servicos");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .ValueGeneratedNever();

        builder.Property(s => s.ClinicaId)
            .IsRequired();

        builder.Property(s => s.Nome)
            .HasMaxLength(Servico.TamanhoMaximoNome)
            .IsRequired();

        builder.Property(s => s.Descricao)
            .HasMaxLength(Servico.TamanhoMaximoDescricao);

        builder.Property(s => s.Valor)
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(s => s.DuracaoMinutos);

        builder.Property(s => s.Ativo)
            .IsRequired();

        builder.Property(s => s.DataCriacaoUtc)
            .IsRequired();

        builder.Property(s => s.DataAtualizacaoUtc);

        builder.HasIndex(s => s.ClinicaId);

        builder.HasOne<Clinica>()
            .WithMany()
            .HasForeignKey(s => s.ClinicaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
