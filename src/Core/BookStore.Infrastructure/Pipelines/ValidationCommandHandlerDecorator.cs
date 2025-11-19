using BookStore.Domain.Common;
using Cortex.Mediator.Commands;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace BookStore.Infrastructure.Pipelines;

/// <summary>
/// Decorator para validação automática de commands usando FluentValidation
/// </summary>
public class ValidationCommandHandlerDecorator<TCommand, TResponse> : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    private readonly ICommandHandler<TCommand, TResponse> _inner;
    private readonly IEnumerable<IValidator<TCommand>> _validators;
    private readonly ILogger<ValidationCommandHandlerDecorator<TCommand, TResponse>> _logger;

    public ValidationCommandHandlerDecorator(
        ICommandHandler<TCommand, TResponse> inner,
        IEnumerable<IValidator<TCommand>> validators,
        ILogger<ValidationCommandHandlerDecorator<TCommand, TResponse>> logger)
    {
        _inner = inner;
        _validators = validators;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TCommand command, CancellationToken cancellationToken)
    {
        var commandName = typeof(TCommand).Name;

        // Se não houver validators registrados, prossegue
        if (!_validators.Any())
        {
            _logger.LogDebug("No validators found for {CommandName}", commandName);
            return await _inner.Handle(command, cancellationToken);
        }

        _logger.LogDebug("Validating {CommandName} with {ValidatorCount} validators",
            commandName, _validators.Count());

        // Executa todas as validações
        var context = new ValidationContext<TCommand>(command);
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
            _logger.LogWarning("Validation failed for {CommandName}. Errors: {ErrorCount}. Details: {@Errors}",
                commandName, failures.Count, failures.Select(f => new { f.PropertyName, f.ErrorMessage }));

            var errorMessages = failures.Select(f => f.ErrorMessage).ToArray();

            // Tenta criar um Result com erro de validação
            var responseType = typeof(TResponse);

            // Verifica se TResponse é um Result<T>
            if (responseType.IsGenericType &&
                responseType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                try
                {
                    // Tenta usar ValidationError primeiro
                    var validationErrorMethod = responseType.GetMethod("ValidationError", 
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static,
                        null,
                        new[] { typeof(string[]) },
                        null);
                    
                    if (validationErrorMethod != null)
                    {
                        var result = validationErrorMethod.Invoke(null, new object[] { errorMessages });
                        _logger.LogDebug("Created ValidationError result for {CommandName}", commandName);
                        return (TResponse)result!;
                    }

                    // Se não encontrou ValidationError, tenta ValidationFailure
                    var validationFailureMethod = responseType.GetMethod("ValidationFailure",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static,
                        null,
                        new[] { typeof(string[]) },
                        null);

                    if (validationFailureMethod != null)
                    {
                        var result = validationFailureMethod.Invoke(null, new object[] { errorMessages });
                        _logger.LogDebug("Created ValidationFailure result for {CommandName}", commandName);
                        return (TResponse)result!;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error creating validation result for {CommandName}, falling back to Failure", commandName);
                }

                // Fallback: cria um Result.Failure com os erros combinados
                _logger.LogWarning("Could not create ValidationError for {CommandName}, falling back to Failure", commandName);
                
                try
                {
                    var failureMethod = responseType.GetMethod("Failure",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static,
                        null,
                        new[] { typeof(string), typeof(string) },
                        null);
                    
                    if (failureMethod != null)
                    {
                        var combinedErrors = string.Join("; ", errorMessages);
                        var result = failureMethod.Invoke(null, new object[] { combinedErrors, "VALIDATION_ERROR" });
                        return (TResponse)result!;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating Failure result for {CommandName}", commandName);
                }
            }

            // Último recurso: lança exceção com detalhes
            _logger.LogError("Could not create any Result type for {CommandName}, throwing ValidationException", commandName);
            throw new ValidationException(failures);
        }

        _logger.LogDebug("Validation succeeded for {CommandName}", commandName);

        // Prossegue para o handler interno
        return await _inner.Handle(command, cancellationToken);
    }
}
