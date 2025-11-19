using BookStore.Domain.Common;
using BookStore.Infrastructure.Controllers;
using BookStore.Infrastructure.Responses;
using Cortex.Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Authors.EditAuthor;

[ApiController]
[Route("api/catalog/authors")]
public class EditAuthorEndpoint(IMediator mediator,
                                ILogger<EditAuthorEndpoint> logger) : BaseEndpoint
{
    /// <summary>
    /// Edits an existing author
    /// </summary>
    /// <param name="id">Author ID</param>
    /// <param name="command">Author update data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated author details</returns>
    /// <response code="200">Author updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Author not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<EditAuthorResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<EditAuthorResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<EditAuthorResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<EditAuthorResponse>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<EditAuthorResponse>>> EditAuthor(
        [FromRoute] int id,
        [FromBody] EditAuthorCommand command,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Received request to edit author: {AuthorId}", id);

        try
        {
            // Crie uma nova instância de EditAuthorCommand com o Id correto
            var updatedCommand = command with { Id = id };
            var result = await mediator.SendCommandAsync<EditAuthorCommand, Result<EditAuthorResponse>>(updatedCommand, cancellationToken);

            if (!result.IsSuccess)
            {
                logger.LogWarning("Failed to edit author. ErrorCode: {ErrorCode}, Message: {Error}", result.ErrorCode, result.ErrorMessage);
                return ToActionResult(result);
            }

            return ToActionResult(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error editing author: {AuthorId}", id);
            return InternalServerError<EditAuthorResponse>();
        }
    }
}
