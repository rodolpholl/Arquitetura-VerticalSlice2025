using Cortex.Mediator.Queries;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace BookStore.Infrastructure.Pipelines;

/// <summary>
/// Decorator para logging e tratamento de erros de queries
/// </summary>
public class LoggingQueryHandlerDecorator<TQuery, TResponse> : IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    private readonly IQueryHandler<TQuery, TResponse> _inner;
    private readonly ILogger<LoggingQueryHandlerDecorator<TQuery, TResponse>> _logger;

    public LoggingQueryHandlerDecorator(
        IQueryHandler<TQuery, TResponse> inner,
        ILogger<LoggingQueryHandlerDecorator<TQuery, TResponse>> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TQuery query, CancellationToken cancellationToken)
    {
        var queryName = typeof(TQuery).Name;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Handling query {QueryName}", queryName);

        try
        {
            var response = await _inner.Handle(query, cancellationToken);

            stopwatch.Stop();

            _logger.LogInformation(
                "Handled query {QueryName} successfully in {ElapsedMilliseconds}ms",
                queryName,
                stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _logger.LogError(
                ex,
                "Error handling query {QueryName} after {ElapsedMilliseconds}ms",
                queryName,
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
                    var errorMessage = $"An error occurred while processing {queryName}: {ex.Message}";
                    var result = failureMethod.Invoke(null, new object[] { errorMessage });
                    return (TResponse)result!;
                }
            }

            // Se não conseguir criar um Result, relança a exceção
            throw;
        }
    }
}
