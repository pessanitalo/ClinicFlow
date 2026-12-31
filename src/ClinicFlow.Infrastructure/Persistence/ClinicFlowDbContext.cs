using ClinicFlow.Domain.Agendamentos.Entities;
using ClinicFlow.Domain.Clientes.Entities;
using ClinicFlow.Domain.Clinicas.Entities;
using ClinicFlow.Domain.ConfiguracoesAtendimento.Entities;
using ClinicFlow.Domain.ContasRecebimento.Entities;
using ClinicFlow.Domain.Pagamentos.Entities;
using ClinicFlow.Domain.Servicos.Entities;
using ClinicFlow.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Persistence;

/// <summary>
/// Contexto do EF Core. Cada entidade é mapeada explicitamente via <see cref="IEntityTypeConfiguration{TEntity}"/>
/// em <c>Persistence/Configurations</c> — nenhum mapeamento é deixado para convenções implícitas (RNF05).
/// </summary>
public class ClinicFlowDbContext : DbContext
{
    public ClinicFlowDbContext(DbContextOptions<ClinicFlowDbContext> options) : base(options)
    {
    }

    public DbSet<Clinica> Clinicas => Set<Clinica>();
    public DbSet<Servico> Servicos => Set<Servico>();
    public DbSet<ConfiguracaoAtendimento> ConfiguracoesAtendimento => Set<ConfiguracaoAtendimento>();
    public DbSet<ContaRecebimento> ContasRecebimento => Set<ContaRecebimento>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ClinicaConfiguration());
        modelBuilder.ApplyConfiguration(new ServicoConfiguration());
        modelBuilder.ApplyConfiguration(new ConfiguracaoAtendimentoConfiguration());
        modelBuilder.ApplyConfiguration(new ContaRecebimentoConfiguration());
        modelBuilder.ApplyConfiguration(new ClienteConfiguration());
        modelBuilder.ApplyConfiguration(new AgendamentoConfiguration());
        modelBuilder.ApplyConfiguration(new PagamentoConfiguration());
    }
}
