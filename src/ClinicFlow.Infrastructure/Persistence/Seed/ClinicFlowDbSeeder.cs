using ClinicFlow.Domain.ConfiguracoesAtendimento.Entities;
using ClinicFlow.Domain.ContasRecebimento.Entities;
using ClinicFlow.Domain.ContasRecebimento.Enums;
using ClinicFlow.Domain.Servicos.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Persistence.Seed;

/// <summary>
/// Popula o banco com dados fictícios de 2 clínicas para facilitar testes manuais durante o
/// desenvolvimento (Fase 1 — "seed de dados de teste"). Não executa em produção pois só roda
/// quando o banco de dados ainda não possui nenhuma clínica cadastrada.
/// </summary>
public static class ClinicFlowDbSeeder
{
    public static async Task SeedAsync(ClinicFlowDbContext contexto, CancellationToken cancellationToken = default)
    {
        await contexto.Database.MigrateAsync(cancellationToken);

        if (await contexto.Clinicas.AnyAsync(cancellationToken))
            return;

        var clinicaOdonto = Domain.Clinicas.Entities.Clinica.Criar(
            nome: "Clínica OdontoSorriso",
            cnpj: "12345678000190",
            email: "contato@odontosorriso.example.com",
            telefone: "11987654321",
            endereco: "Rua das Flores, 123 - São Paulo/SP");

        var clinicaFisio = Domain.Clinicas.Entities.Clinica.Criar(
            nome: "Clínica FisioVida",
            cnpj: "98765432000110",
            email: "contato@fisiovida.example.com",
            telefone: "11912345678",
            endereco: "Av. Paulista, 1000 - São Paulo/SP");

        await contexto.Clinicas.AddRangeAsync([clinicaOdonto, clinicaFisio], cancellationToken);

        var servicosOdonto = new[]
        {
            Servico.Criar(clinicaOdonto.Id, "Consulta de Avaliação", "Avaliação odontológica inicial", 120m, 30),
            Servico.Criar(clinicaOdonto.Id, "Limpeza Dental", "Profilaxia e remoção de tártaro", 150m, 45),
            Servico.Criar(clinicaOdonto.Id, "Extração de Dente", "Extração simples", 250m, 60),
        };

        var servicosFisio = new[]
        {
            Servico.Criar(clinicaFisio.Id, "Sessão de Fisioterapia", "Sessão individual de fisioterapia", 100m, null),
            Servico.Criar(clinicaFisio.Id, "Avaliação Postural", "Avaliação completa da postura", 130m, 60),
        };

        await contexto.Servicos.AddRangeAsync([.. servicosOdonto, .. servicosFisio], cancellationToken);

        var configuracoesOdonto = DiasDeSegundaASabado()
            .Select(dia => ConfiguracaoAtendimento.Criar(
                clinicaOdonto.Id, dia, new TimeOnly(9, 0), new TimeOnly(19, 0), duracaoSlotMinutos: 30,
                pausaInicio: new TimeOnly(12, 0), pausaFim: new TimeOnly(13, 0)))
            .ToList();

        var configuracoesFisio = DiasDeSegundaASexta()
            .Select(dia => ConfiguracaoAtendimento.Criar(
                clinicaFisio.Id, dia, new TimeOnly(8, 0), new TimeOnly(18, 0), duracaoSlotMinutos: 60))
            .ToList();

        await contexto.ConfiguracoesAtendimento.AddRangeAsync([.. configuracoesOdonto, .. configuracoesFisio], cancellationToken);

        var contaOdonto = ContaRecebimento.Criar(clinicaOdonto.Id, "Conta principal ASAAS", ProvedorPagamento.Asaas, "odontosorriso@pix.example.com", principal: true);
        var contaFisio = ContaRecebimento.Criar(clinicaFisio.Id, "Conta principal Mercado Pago", ProvedorPagamento.MercadoPago, "fisiovida@pix.example.com", principal: true);

        await contexto.ContasRecebimento.AddRangeAsync([contaOdonto, contaFisio], cancellationToken);

        await contexto.SaveChangesAsync(cancellationToken);
    }

    private static IEnumerable<DayOfWeek> DiasDeSegundaASabado() =>
    [
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
        DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday,
    ];

    private static IEnumerable<DayOfWeek> DiasDeSegundaASexta() =>
    [
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
        DayOfWeek.Thursday, DayOfWeek.Friday,
    ];
}
