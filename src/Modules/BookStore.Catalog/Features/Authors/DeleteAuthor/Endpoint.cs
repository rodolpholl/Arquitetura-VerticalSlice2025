using BookStore.Domain.Common;
using BookStore.Infrastructure.Controllers;
using BookStore.Infrastructure.Responses;
using Cortex.Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Authors.DeleteAuthor;

[ApiController]
[Route("api/catalog/authors")]
public class DeleteAuthorEndpoint(IMediator mediator,
                                  ILogger<DeleteAuthorEndpoint> logger) : BaseEndpoint
{
    /// <summary>
    /// Soft deletes an author
    /// </summary>
    /// <param name="id">Author ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Deleted author details</returns>
    /// <response code="200">Author deleted successfully</response>
    /// <response code="404">Author not found</response>
    /// <response code="409">Author already deleted or has published books</response>
    /// <response code="500">Internal server error</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<DeleteAuthorResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<DeleteAuthorResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<DeleteAuthorResponse>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<DeleteAuthorResponse>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<DeleteAuthorResponse>>> DeleteAuthor(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Received request to delete author: {AuthorId}", id);

        try
        {
            // Criar o comando com o Id da rota
            var command = new DeleteAuthorCommand { Id = id };

            var result = await mediator.SendCommandAsync<DeleteAuthorCommand, Result<DeleteAuthorResponse>>(command, cancellationToken);

            if (!result.IsSuccess)
            {
                logger.LogWarning("Failed to delete author. ErrorCode: {ErrorCode}, Message: {Error}", result.ErrorCode, result.ErrorMessage);
                return ToActionResult(result);
            }

            return ToActionResult(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error deleting author: {AuthorId}", id);
            return InternalServerError<DeleteAuthorResponse>();
        }
    }
}
