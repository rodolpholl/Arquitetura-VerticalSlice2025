using BookStore.Domain.Common;
using Cortex.Mediator.Queries;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Authors.ListAuthors;

public class ListAuthorsHandler(ListAuthorsRepository repository,
                                ILogger<ListAuthorsHandler> logger) : IQueryHandler<ListAuthorsQuery, Result<ListAuthorsResponse>>
{
    public async Task<Result<ListAuthorsResponse>> Handle(ListAuthorsQuery query, CancellationToken cancellationToken)
    {
        logger.LogInformation("Listing authors with filter - Page: {Page}, PageSize: {PageSize}, Filter: {Filter}",
            query.Page, query.PageSize, query.Filter);

        try
        {
            var (authors, totalCount) = await repository.GetAuthorsAsync(query, cancellationToken);

            var authorSummaries = authors.Select(a => new AuthorSummary(
                Id: a.Id,
                Name: a.Name,
                Biography: a.Biography,
                BirthDate: a.BirthDate,
                Nationality: a.Nationality,
                Age: a.Age,
                HasBiography: a.HasBiography,
                CreatedAt: a.CreatedAt
            ));

            var totalPages = (int)Math.Ceiling((double)totalCount / query.PageSize);

            var response = new ListAuthorsResponse(
                Items: authorSummaries,
                Page: query.Page,
                PageSize: query.PageSize,
                TotalCount: totalCount,
                TotalPages: totalPages
            );

            logger.LogInformation("Authors listed successfully. Total: {TotalCount}, Page: {Page}/{TotalPages}",
                totalCount, query.Page, totalPages);

            return Result<ListAuthorsResponse>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error listing authors with filter - Page: {Page}, PageSize: {PageSize}, Filter: {Filter}",
                query.Page, query.PageSize, query.Filter);
            return Result<ListAuthorsResponse>.Failure("An error occurred while retrieving authors");
        }
    }
}
