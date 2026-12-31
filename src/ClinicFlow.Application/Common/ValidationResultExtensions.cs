using FluentValidation.Results;

namespace ClinicFlow.Application.Common;

public static class ValidationResultExtensions
{
    /// <summary>Concatena todas as mensagens de erro de validação em uma única string legível.</summary>
    public static string ParaMensagemUnica(this ValidationResult resultado) =>
        string.Join(" | ", resultado.Errors.Select(e => e.ErrorMessage));
}
