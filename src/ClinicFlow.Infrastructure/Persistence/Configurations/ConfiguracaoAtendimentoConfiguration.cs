using ClinicFlow.Domain.Clinicas.Entities;
using ClinicFlow.Domain.ConfiguracoesAtendimento.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Persistence.Configurations;

public class ConfiguracaoAtendimentoConfiguration : IEntityTypeConfiguration<ConfiguracaoAtendimento>
{
    public void Configure(EntityTypeBuilder<ConfiguracaoAtendimento> builder)
    {
        builder.ToTable("ConfiguracoesAtendimento");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.Property(c => c.ClinicaId)
            .IsRequired();

        builder.Property(c => c.DiaSemana)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.HoraInicio)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(c => c.HoraFim)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(c => c.DuracaoSlotMinutos)
            .IsRequired();

        builder.Property(c => c.PausaInicio)
            .HasColumnType("time");

        builder.Property(c => c.PausaFim)
            .HasColumnType("time");

        builder.Property(c => c.Ativo)
            .IsRequired();

        builder.Property(c => c.DataCriacaoUtc)
            .IsRequired();

        builder.Property(c => c.DataAtualizacaoUtc);

        builder.HasIndex(c => new { c.ClinicaId, c.DiaSemana })
            .IsUnique();

        builder.HasOne<Clinica>()
            .WithMany()
            .HasForeignKey(c => c.ClinicaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
