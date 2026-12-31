using ClinicFlow.Domain.Clinicas.Entities;
using ClinicFlow.Domain.Repositories;
using ClinicFlow.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Persistence.Repositories;

public class ClinicaRepository : Repository<Clinica>, IClinicaRepository
{
    public ClinicaRepository(ClinicFlowDbContext contexto) : base(contexto)
    {
    }

    public async Task<IReadOnlyList<Clinica>> ListarAsync(CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking().OrderBy(c => c.Nome).ToListAsync(cancellationToken);

    public async Task<bool> ExisteComCnpjAsync(string cnpjNumero, Guid? ignorarId = null, CancellationToken cancellationToken = default)
    {
        // Comparação pela propriedade convertida como um todo (Cnpj -> string), não por sub-propriedade,
        // pois o EF Core não consegue traduzir acesso a membros de um Value Object convertido em SQL.
        var cnpj = Cnpj.Criar(cnpjNumero);
        var query = DbSet.Where(c => c.Cnpj == cnpj);

        if (ignorarId.HasValue)
            query = query.Where(c => c.Id != ignorarId.Value);

        return await query.AnyAsync(cancellationToken);
    }
}
