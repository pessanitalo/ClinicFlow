using ClinicFlow.Domain.Repositories;
using ClinicFlow.Domain.Servicos.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Persistence.Repositories;

public class ServicoRepository : Repository<Servico>, IServicoRepository
{
    public ServicoRepository(ClinicFlowDbContext contexto) : base(contexto)
    {
    }

    public async Task<IReadOnlyList<Servico>> ListarPorClinicaAsync(
        Guid clinicaId, bool apenasAtivos = false, CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsNoTracking().Where(s => s.ClinicaId == clinicaId);

        if (apenasAtivos)
            query = query.Where(s => s.Ativo);

        return await query.OrderBy(s => s.Nome).ToListAsync(cancellationToken);
    }

    public Task<Servico?> ObterPorIdEClinicaAsync(Guid id, Guid clinicaId, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(s => s.Id == id && s.ClinicaId == clinicaId, cancellationToken);
}
