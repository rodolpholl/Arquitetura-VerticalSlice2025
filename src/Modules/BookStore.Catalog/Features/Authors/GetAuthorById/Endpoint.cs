using BookStore.Domain.Common;
using BookStore.Infrastructure.Controllers;
using BookStore.Infrastructure.Responses;
using Cortex.Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Authors.GetAuthorById;

[ApiController]
[Route("api/catalog/authors")]
public class GetAuthorByIdEndpoint(IMediator mediator,
                                   ILogger<GetAuthorByIdEndpoint> logger) : BaseEndpoint
{
    /// <summary>
    /// Gets an author by ID
    /// </summary>
    /// <param name="id">Author ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Author details</returns>
    /// <response code="200">Author found successfully</response>
    /// <response code="404">Author not found</response>
    /// <response code="500">Internal server error</response>
    [HttpGet("{id:int}", Name = "GetAuthorById")]
    [ProducesResponseType(typeof(ApiResponse<GetAuthorByIdResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<GetAuthorByIdResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<GetAuthorByIdResponse>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<GetAuthorByIdResponse>>> GetAuthorById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Received request to get author by ID: {AuthorId}", id);

        try
        {
            var result = await mediator.SendQueryAsync<GetAuthorByIdQuery, Result<GetAuthorByIdResponse>>(new(id), cancellationToken);

            logger.LogInformation("Get author by ID completed. Success: {IsSuccess}, ErrorCode: {ErrorCode}",
                result.IsSuccess, result.ErrorCode);

            return ToActionResult(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error getting author by ID: {AuthorId}", id);
            return InternalServerError<GetAuthorByIdResponse>();
        }
    }
}
