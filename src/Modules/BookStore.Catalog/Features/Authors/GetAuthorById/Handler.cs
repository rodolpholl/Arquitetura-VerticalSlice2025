using BookStore.Domain.Common;
using Cortex.Mediator.Queries;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Authors.GetAuthorById;

public class GetAuthorByIdHandler(GetAuthorByIdRepository repository,
                                  ILogger<GetAuthorByIdHandler> logger) :
    IQueryHandler<GetAuthorByIdQuery, Result<GetAuthorByIdResponse>>
{
    public async Task<Result<GetAuthorByIdResponse>> Handle(GetAuthorByIdQuery query, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Getting author by ID: {AuthorId}", query.Id);

            var author = await repository.GetAuthorByIdAsync(query.Id, cancellationToken);

            if (author == null)
            {
                logger.LogWarning("Author with ID {AuthorId} not found", query.Id);
                return Result<GetAuthorByIdResponse>.NotFound("Author not found");
            }

            var response = new GetAuthorByIdResponse(
                    Id: author.Id,
                    Name: author.Name,
                    Biography: author.Biography,
                    BirthDate: author.BirthDate,
                    Nationality: author.Nationality,
                    Age: author.Age,
                    HasBiography: author.HasBiography,
                    HasNationality: author.HasNationality,
                    BooksCount: author.BooksCount,
                    HasPublishedBooks: author.HasPublishedBooks,
                    CreatedAt: author.CreatedAt,
                    UpdatedAt: author.UpdatedAt,
                    CreatedBy: author.CreatedBy,
                    UpdatedBy: author.UpdatedBy
                );

            logger.LogInformation("Author found with ID: {AuthorId}", query.Id);
            return Result<GetAuthorByIdResponse>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting author by ID: {AuthorId}", query.Id);
            return Result<GetAuthorByIdResponse>.Failure("An error occurred while retrieving the author");
        }
    }
}
