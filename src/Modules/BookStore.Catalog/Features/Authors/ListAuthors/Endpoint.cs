using BookStore.Domain.Common;
using BookStore.Infrastructure.Controllers;
using BookStore.Infrastructure.Responses;
using Cortex.Mediator;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Authors.ListAuthors;

[ApiController]
[Route("api/catalog/authors")]
public class ListAuthorsEndpoint(
    IMediator mediator,
    IValidator<ListAuthorsQuery> queryValidator,
    ILogger<ListAuthorsEndpoint> logger) : BaseEndpoint
{
    /// <summary>
    /// Lists authors with optional general filter and pagination
    /// </summary>
    /// <param name="filter">General filter applied to name, biography and nationality (partial match)</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Items per page (default: 10, max: 100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of authors</returns>
    /// <response code="200">Authors retrieved successfully</response>
    /// <response code="400">Invalid query parameters</response>
    /// <response code="500">Internal server error</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ListAuthorsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ListAuthorsResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<ListAuthorsResponse>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ListAuthorsResponse>>> ListAuthors(
        [FromQuery] string? filter,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Received request to list authors - Page: {Page}, PageSize: {PageSize}, Filter: {Filter}",
            page, pageSize, filter);

        try
        {
            // Criar a query com os parâmetros
            var query = new ListAuthorsQuery(
                Filter: filter,
                Page: page,
                PageSize: pageSize
            );

            // Validar a query
            var validationResult = await queryValidator.ValidateAsync(query, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                logger.LogWarning("Query validation failed: {Errors}", string.Join(", ", errors));
                return BadRequest(ApiResponse<ListAuthorsResponse>.ValidationErrorResponse(errors));
            }

            var result = await mediator.SendQueryAsync<ListAuthorsQuery, Result<ListAuthorsResponse>>(query, cancellationToken);

            if (!result.IsSuccess)
            {
                logger.LogWarning("Failed to list authors. ErrorCode: {ErrorCode}, Message: {Error}",
                    result.ErrorCode, result.ErrorMessage);
                return ToActionResult(result);
            }

            return ToActionResult(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error listing authors - Page: {Page}, PageSize: {PageSize}, Filter: {Filter}",
                page, pageSize, filter);
            return InternalServerError<ListAuthorsResponse>();
        }
    }
}
