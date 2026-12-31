using ClinicFlow.Domain.Clientes.Entities;

namespace ClinicFlow.Domain.Repositories;

public interface IClienteRepository : IRepository<Cliente>
{
    Task<Cliente?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<Cliente?> ObterPorGoogleIdAsync(string googleId, CancellationToken cancellationToken = default);
}
