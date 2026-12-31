using ClinicFlow.Application.Common;
using ClinicFlow.Domain.Agendamentos.Services;
using ClinicFlow.Domain.ContasRecebimento.Services;
using ClinicFlow.Domain.Repositories;
using ClinicFlow.Infrastructure.Persistence;
using ClinicFlow.Infrastructure.Persistence.Repositories;
using ClinicFlow.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicFlow.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("A connection string 'Default' não foi configurada.");

        services.AddDbContext<ClinicFlowDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IClinicaRepository, ClinicaRepository>();
        services.AddScoped<IServicoRepository, ServicoRepository>();
        services.AddScoped<IConfiguracaoAtendimentoRepository, ConfiguracaoAtendimentoRepository>();
        services.AddScoped<IContaRecebimentoRepository, ContaRecebimentoRepository>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();
        services.AddScoped<IPagamentoRepository, PagamentoRepository>();

        services.AddSingleton<IContaRecebimentoDomainService, ContaRecebimentoDomainService>();
        services.AddSingleton<IGeradorDeSlotsService, GeradorDeSlotsService>();

        services.AddScoped<IClinicaContext, ClinicaContextFixo>();

        return services;
    }
}
