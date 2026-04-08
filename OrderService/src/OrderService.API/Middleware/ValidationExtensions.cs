using FluentValidation;

namespace OrderService.API.Middleware;

/// <summary>
/// Intercepta requisições antes de chegarem ao controller,
/// valida automaticamente usando FluentValidation e retorna 400
/// com lista de erros estruturada se inválido.
/// </summary>
public static class ValidationExtensions
{
    /// <summary>
    /// Valida um request manualmente dentro de um use case ou controller.
    /// Retorna null se válido, ou um dicionário de erros se inválido.
    /// </summary>
    public static async Task<Dictionary<string, string[]>?> ValidateAsync<T>(
        this IValidator<T> validator, T instance)
    {
        var result = await validator.ValidateAsync(instance);
        if (result.IsValid) return null;

        return result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );
    }
}
