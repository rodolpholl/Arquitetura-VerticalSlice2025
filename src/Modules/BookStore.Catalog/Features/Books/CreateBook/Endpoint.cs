using BookStore.Domain.Common;
using BookStore.Infrastructure.Controllers;
using BookStore.Infrastructure.Responses;
using Cortex.Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Books.CreateBook;

[ApiController]
[Route("api/catalog/books")]
public class CreateBookEndpoint(
    IMediator mediator,
    ILogger<CreateBookEndpoint> logger) : BaseEndpoint
{
    /// <summary>
    /// Creates a new book
    /// </summary>
    /// <param name="command">Book creation data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created book details</returns>
    /// <response code="201">Book created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Author not found</response>
    /// <response code="409">Book with the same ISBN already exists</response>
    /// <response code="500">Internal server error</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CreateBookResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<CreateBookResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<CreateBookResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<CreateBookResponse>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<CreateBookResponse>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<CreateBookResponse>>> CreateBook(
        [FromBody] CreateBookCommand command,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Received request to create book: {BookTitle}", command.Title);

        try
        {
            // Executar command via Cortex.Mediator
            var result = await mediator.SendCommandAsync<CreateBookCommand, Result<CreateBookResponse>>(command, cancellationToken);

            // Usa o método base para converter Result em ActionResult apropriado
            if (!result.IsSuccess)
            {
                logger.LogWarning("Failed to create book. ErrorCode: {ErrorCode}, Message: {Error}, ValidationErrors: {ValidationErrorCount}",
                    result.ErrorCode, result.ErrorMessage, result.ValidationErrors?.Count ?? 0);

                return ToActionResult(result);
            }

            logger.LogInformation("Book created successfully with ID: {BookId}", result.Data!.Id);

            // Retorna 201 Created com location header
            return ToCreatedAtRouteResult(
                result,
                "GetBookById",
                new { id = result.Data!.Id },
                "Book created successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error creating book: {BookTitle}", command.Title);
            return InternalServerError<CreateBookResponse>();
        }
    }
}
