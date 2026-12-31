using ClinicFlow.Domain.Agendamentos.Entities;
using ClinicFlow.Domain.Clientes.Entities;
using ClinicFlow.Domain.Clinicas.Entities;
using ClinicFlow.Domain.Servicos.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Persistence.Configurations;

public class AgendamentoConfiguration : IEntityTypeConfiguration<Agendamento>
{
    public void Configure(EntityTypeBuilder<Agendamento> builder)
    {
        builder.ToTable("Agendamentos");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .ValueGeneratedNever();

        builder.Property(a => a.ClinicaId)
            .IsRequired();

        builder.Property(a => a.ServicoId)
            .IsRequired();

        builder.Property(a => a.ClienteId)
            .IsRequired();

        builder.Property(a => a.DataHoraInicioUtc)
            .IsRequired();

        builder.Property(a => a.DataHoraFimUtc)
            .IsRequired();

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.ExpiraEmUtc);

        builder.Property(a => a.DataCriacaoUtc)
            .IsRequired();

        builder.Property(a => a.DataAtualizacaoUtc);

        // Consulta de disponibilidade/conflito filtra sempre por clínica + período (RF08/RN02).
        builder.HasIndex(a => new { a.ClinicaId, a.DataHoraInicioUtc, a.DataHoraFimUtc });

        builder.HasOne<Clinica>()
            .WithMany()
            .HasForeignKey(a => a.ClinicaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Servico>()
            .WithMany()
            .HasForeignKey(a => a.ServicoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Cliente>()
            .WithMany()
            .HasForeignKey(a => a.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
