using ClinicFlow.Domain.Agendamentos.Entities;
using ClinicFlow.Domain.Pagamentos.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Persistence.Configurations;

public class PagamentoConfiguration : IEntityTypeConfiguration<Pagamento>
{
    public void Configure(EntityTypeBuilder<Pagamento> builder)
    {
        builder.ToTable("Pagamentos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        builder.Property(p => p.AgendamentoId)
            .IsRequired();

        builder.Property(p => p.Provedor)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.Valor)
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(p => p.QrCode)
            .HasMaxLength(Pagamento.TamanhoMaximoQrCode)
            .IsRequired();

        builder.Property(p => p.ReferenciaExterna)
            .HasMaxLength(Pagamento.TamanhoMaximoReferenciaExterna)
            .IsRequired();

        builder.Property(p => p.ConfirmadoEmUtc);

        builder.Property(p => p.DataCriacaoUtc)
            .IsRequired();

        builder.Property(p => p.DataAtualizacaoUtc);

        builder.HasIndex(p => p.AgendamentoId);

        builder.HasIndex(p => p.ReferenciaExterna)
            .IsUnique();

        builder.HasOne<Agendamento>()
            .WithMany()
            .HasForeignKey(p => p.AgendamentoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
