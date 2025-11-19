using BookStore.Domain.Common;
using Cortex.Mediator.Queries;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace BookStore.Infrastructure.Pipelines;

/// <summary>
/// Decorator para validação automática de queries usando FluentValidation
/// </summary>
public class ValidationQueryHandlerDecorator<TQuery, TResponse> : IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    private readonly IQueryHandler<TQuery, TResponse> _inner;
    private readonly IEnumerable<IValidator<TQuery>> _validators;
    private readonly ILogger<ValidationQueryHandlerDecorator<TQuery, TResponse>> _logger;

    public ValidationQueryHandlerDecorator(
        IQueryHandler<TQuery, TResponse> inner,
        IEnumerable<IValidator<TQuery>> validators,
        ILogger<ValidationQueryHandlerDecorator<TQuery, TResponse>> logger)
    {
        _inner = inner;
        _validators = validators;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TQuery query, CancellationToken cancellationToken)
    {
        var queryName = typeof(TQuery).Name;

        // Se não houver validators registrados, prossegue
        if (!_validators.Any())
        {
            _logger.LogDebug("No validators found for {QueryName}", queryName);
            return await _inner.Handle(query, cancellationToken);
        }

        _logger.LogDebug("Validating {QueryName} with {ValidatorCount} validators",
            queryName, _validators.Count());

        // Executa todas as validações
        var context = new ValidationContext<TQuery>(query);
        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        // Coleta todos os erros
        var failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(error => error != null)
            .ToList();

        // Se houver erros de validação, retorna um resultado de erro
        if (failures.Any())
        {
            _logger.LogWarning("Validation failed for {QueryName}. Errors: {ErrorCount}. Details: {@Errors}",
                queryName, failures.Count, failures.Select(f => new { f.PropertyName, f.ErrorMessage }));

            var errorMessages = failures.Select(f => f.ErrorMessage).ToArray();

            // Tenta criar um Result com erro de validação
            var responseType = typeof(TResponse);

            // Verifica se TResponse é um Result<T>
            if (responseType.IsGenericType &&
                responseType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                var validationErrorMethod = responseType.GetMethod("ValidationError", new[] { typeof(string[]) });
                if (validationErrorMethod != null)
                {
                    var result = validationErrorMethod.Invoke(null, new object[] { errorMessages });
                    _logger.LogDebug("Created ValidationError result for {QueryName}", queryName);
                    return (TResponse)result!;
                }
            }

            // Fallback: se não conseguir criar um Result.ValidationError, cria um Result.Failure
            _logger.LogWarning("Could not create ValidationError for {QueryName}, falling back to Failure", queryName);
            
            var failureMethod = responseType.GetMethod("Failure", new[] { typeof(string) });
            if (failureMethod != null)
            {
                var combinedErrors = string.Join("; ", errorMessages);
                var result = failureMethod.Invoke(null, new object[] { $"Validation failed: {combinedErrors}" });
                return (TResponse)result!;
            }

            // Último recurso: lança exceção com detalhes
            _logger.LogError("Could not create any Result type for {QueryName}, throwing ValidationException", queryName);
            throw new ValidationException(failures);
        }

        _logger.LogDebug("Validation succeeded for {QueryName}", queryName);

        // Prossegue para o handler interno
        return await _inner.Handle(query, cancellationToken);
    }
}
