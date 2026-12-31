namespace ClinicFlow.Domain.Validation;

/// <summary>
/// Exceção lançada quando um invariante de domínio é violado (ex.: criar uma entidade em estado inválido).
/// Deve ser usada apenas para violações de invariante que nunca deveriam ocorrer se as camadas
/// superiores validarem a entrada corretamente — erros esperados de negócio devem usar <see cref="Common.Result"/>.
/// </summary>
public class DomainExceptionValidation : Exception
{
    public DomainExceptionValidation(string erro) : base(erro)
    {
    }

    public static void Quando(bool condicao, string mensagem)
    {
        if (condicao)
            throw new DomainExceptionValidation(mensagem);
    }
}
