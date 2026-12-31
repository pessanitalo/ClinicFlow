namespace ClinicFlow.Application.Common;

/// <summary>
/// Fornece a clínica "atual" para os casos de uso, garantindo o isolamento entre clínicas (RN05)
/// sem que o cliente da API precise (ou consiga) informar livremente o ClinicaId de outra clínica.
/// <para>
/// Nesta fase, sem login real implementado (Fase 5), a implementação concreta retorna um valor fixo
/// configurado em <c>appsettings</c>. Quando o login via Google for implementado, esta interface passará
/// a ser implementada a partir das claims do usuário autenticado — os casos de uso que a consomem não
/// precisarão mudar.
/// </para>
/// </summary>
public interface IClinicaContext
{
    Guid ClinicaId { get; }
}
