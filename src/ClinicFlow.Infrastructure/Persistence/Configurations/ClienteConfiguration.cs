using ClinicFlow.Domain.Clientes.Entities;
using ClinicFlow.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Persistence.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.Property(c => c.Nome)
            .HasMaxLength(Cliente.TamanhoMaximoNome)
            .IsRequired();

        builder.Property(c => c.Email)
            .HasConversion(email => email.Endereco, valor => Email.Criar(valor))
            .HasColumnName("Email")
            .HasMaxLength(Email.TamanhoMaximo)
            .IsRequired();

        builder.Property(c => c.Telefone)
            .HasMaxLength(Cliente.TamanhoMaximoTelefone);

        builder.Property(c => c.GoogleId)
            .HasMaxLength(Cliente.TamanhoMaximoGoogleId);

        builder.Property(c => c.DataCriacaoUtc)
            .IsRequired();

        builder.Property(c => c.DataAtualizacaoUtc);

        builder.HasIndex(c => c.Email)
            .IsUnique();

        builder.HasIndex(c => c.GoogleId)
            .IsUnique();
    }
}
