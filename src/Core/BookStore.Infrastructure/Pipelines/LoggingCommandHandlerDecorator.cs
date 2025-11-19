using Cortex.Mediator.Commands;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace BookStore.Infrastructure.Pipelines;

/// <summary>
/// Decorator para logging e tratamento de erros de commands
/// </summary>
public class LoggingCommandHandlerDecorator<TCommand, TResponse> : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    private readonly ICommandHandler<TCommand, TResponse> _inner;
    private readonly ILogger<LoggingCommandHandlerDecorator<TCommand, TResponse>> _logger;

    public LoggingCommandHandlerDecorator(
        ICommandHandler<TCommand, TResponse> inner,
        ILogger<LoggingCommandHandlerDecorator<TCommand, TResponse>> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TCommand command, CancellationToken cancellationToken)
    {
        var commandName = typeof(TCommand).Name;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Handling command {CommandName}", commandName);

        try
        {
            var response = await _inner.Handle(command, cancellationToken);

            stopwatch.Stop();

            _logger.LogInformation(
                "Handled command {CommandName} successfully in {ElapsedMilliseconds}ms",
                commandName,
                stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _logger.LogError(
                ex,
                "Error handling command {CommandName} after {ElapsedMilliseconds}ms",
                commandName,
                stopwatch.ElapsedMilliseconds);

            // Tenta criar um Result com erro
            var responseType = typeof(TResponse);

            // Verifica se TResponse é um Result<T>
            if (responseType.IsGenericType &&
                responseType.GetGenericTypeDefinition() == typeof(Domain.Common.Result<>))
            {
                var failureMethod = responseType.GetMethod("Failure", new[] { typeof(string) });
                if (failureMethod != null)
                {
                    var errorMessage = $"An error occurred while processing {commandName}: {ex.Message}";
                    var result = failureMethod.Invoke(null, new object[] { errorMessage });
                    return (TResponse)result!;
                }
            }

            // Se não conseguir criar um Result, relança a exceção
            throw;
        }
    }
}
