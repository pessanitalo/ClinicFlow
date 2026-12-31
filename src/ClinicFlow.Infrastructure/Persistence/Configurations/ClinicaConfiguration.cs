using ClinicFlow.Domain.Clinicas.Entities;
using ClinicFlow.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Persistence.Configurations;

/// <summary>
/// Mapeamento explícito da entidade <see cref="Clinica"/> — nenhuma coluna usa tamanho
/// padrão/implícito do EF Core (RNF05).
/// </summary>
public class ClinicaConfiguration : IEntityTypeConfiguration<Clinica>
{
    public void Configure(EntityTypeBuilder<Clinica> builder)
    {
        builder.ToTable("Clinicas");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.Property(c => c.Nome)
            .HasMaxLength(Clinica.TamanhoMaximoNome)
            .IsRequired();

        builder.Property(c => c.Cnpj)
            .HasConversion(cnpj => cnpj.Numero, valor => Cnpj.Criar(valor))
            .HasColumnName("Cnpj")
            .HasMaxLength(Cnpj.Tamanho)
            .IsRequired();

        builder.Property(c => c.Email)
            .HasConversion(email => email.Endereco, valor => Email.Criar(valor))
            .HasColumnName("Email")
            .HasMaxLength(Email.TamanhoMaximo)
            .IsRequired();

        builder.Property(c => c.Telefone)
            .HasMaxLength(Clinica.TamanhoMaximoTelefone)
            .IsRequired();

        builder.Property(c => c.Endereco)
            .HasMaxLength(Clinica.TamanhoMaximoEndereco);

        builder.Property(c => c.LogoUrl)
            .HasMaxLength(Clinica.TamanhoMaximoLogoUrl);

        builder.Property(c => c.Ativa)
            .IsRequired();

        builder.Property(c => c.DataCriacaoUtc)
            .IsRequired();

        builder.Property(c => c.DataAtualizacaoUtc);

        builder.HasIndex(c => c.Cnpj)
            .IsUnique();
    }
}
