using ClinicFlow.Application.ConfiguracoesAtendimento.UseCases;
using ClinicFlow.Application.ContasRecebimento.UseCases;
using ClinicFlow.Application.Servicos.UseCases;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining(typeof(DependencyInjection));

        // Serviços
        services.AddScoped<ICriarServicoUseCase, CriarServicoUseCase>();
        services.AddScoped<IAtualizarServicoUseCase, AtualizarServicoUseCase>();
        services.AddScoped<IAtivarInativarServicoUseCase, AtivarInativarServicoUseCase>();
        services.AddScoped<IListarServicosUseCase, ListarServicosUseCase>();

        // Configuração de atendimento
        services.AddScoped<IDefinirConfiguracaoAtendimentoUseCase, DefinirConfiguracaoAtendimentoUseCase>();
        services.AddScoped<IListarConfiguracoesAtendimentoUseCase, ListarConfiguracoesAtendimentoUseCase>();
        services.AddScoped<IRemoverConfiguracaoAtendimentoUseCase, RemoverConfiguracaoAtendimentoUseCase>();

        // Contas de recebimento
        services.AddScoped<ICriarContaRecebimentoUseCase, CriarContaRecebimentoUseCase>();
        services.AddScoped<IAtualizarContaRecebimentoUseCase, AtualizarContaRecebimentoUseCase>();
        services.AddScoped<IAtivarInativarContaRecebimentoUseCase, AtivarInativarContaRecebimentoUseCase>();
        services.AddScoped<IDefinirContaPrincipalUseCase, DefinirContaPrincipalUseCase>();
        services.AddScoped<IListarContasRecebimentoUseCase, ListarContasRecebimentoUseCase>();

        return services;
    }
}
