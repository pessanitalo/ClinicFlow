using ClinicFlow.Domain.Clinicas.Entities;

namespace ClinicFlow.Domain.Repositories;

public interface IClinicaRepository : IRepository<Clinica>
{
    Task<IReadOnlyList<Clinica>> ListarAsync(CancellationToken cancellationToken = default);

    Task<bool> ExisteComCnpjAsync(string cnpjNumero, Guid? ignorarId = null, CancellationToken cancellationToken = default);
}
