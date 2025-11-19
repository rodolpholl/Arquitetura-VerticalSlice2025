using BookStore.Domain.Common;
using BookStore.Infrastructure.Controllers;
using BookStore.Infrastructure.Responses;
using Cortex.Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Authors.CreateAuthor;

[ApiController]
[Route("api/catalog/authors")]
public class CreateAuthorEndpoint(IMediator mediator,
                                  ILogger<CreateAuthorEndpoint> logger) : BaseEndpoint
{
    /// <summary>
    /// Creates a new author
    /// </summary>
    /// <param name="command">Author creation data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created author details</returns>
    /// <response code="201">Author created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="409">Author with the same name already exists</response>
    /// <response code="500">Internal server error</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CreateAuthorResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<CreateAuthorResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<CreateAuthorResponse>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<CreateAuthorResponse>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<CreateAuthorResponse>>> CreateAuthor(
        [FromBody] CreateAuthorCommand command,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Received request to create author: {AuthorName}", command.Name);

        try
        {
            // Executar command via Cortex.Mediator
            var result = await mediator.SendCommandAsync<CreateAuthorCommand, Result<CreateAuthorResponse>>(command, cancellationToken);

            // Usa o método base para converter Result em ActionResult apropriado
            if (!result.IsSuccess)
            {
                logger.LogWarning("Failed to create author. ErrorCode: {ErrorCode}, Message: {Error}, ValidationErrors: {ValidationErrorCount}",
                    result.ErrorCode, result.ErrorMessage, result.ValidationErrors?.Count ?? 0);

                return ToActionResult(result);
            }

            logger.LogInformation("Author created successfully with ID: {AuthorId}", result.Data!.Id);

            // Retorna 201 Created com location header
            return ToCreatedAtRouteResult(
                result,
                "GetAuthorById",
                new { id = result.Data!.Id },
                "Author created successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error creating author: {AuthorName}", command.Name);
            return InternalServerError<CreateAuthorResponse>();
        }
    }
}

