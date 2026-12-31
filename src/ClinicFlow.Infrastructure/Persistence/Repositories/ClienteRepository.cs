using ClinicFlow.Domain.Clientes.Entities;
using ClinicFlow.Domain.Repositories;
using ClinicFlow.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Persistence.Repositories;

public class ClienteRepository : Repository<Cliente>, IClienteRepository
{
    public ClienteRepository(ClinicFlowDbContext contexto) : base(contexto)
    {
    }

    public Task<Cliente?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var emailVo = Email.Criar(email);
        return DbSet.FirstOrDefaultAsync(c => c.Email == emailVo, cancellationToken);
    }

    public Task<Cliente?> ObterPorGoogleIdAsync(string googleId, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(c => c.GoogleId == googleId, cancellationToken);
}
