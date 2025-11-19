using BookStore.Domain.Common;
using BookStore.Domain.Entities;
using Cortex.Mediator.Commands;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Authors.DeleteAuthor;

public class DeleteAuthorHandler(DeleteAuthorRepository repository,
                                 ILogger<DeleteAuthorHandler> logger) : ICommandHandler<DeleteAuthorCommand, Result<DeleteAuthorResponse>>
{
    public async Task<Result<DeleteAuthorResponse>> Handle(DeleteAuthorCommand command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Soft deleting author with ID: {AuthorId}", command.Id);

        try
        {
            var author = await repository.GetByIdAsync(command.Id, cancellationToken);
            if (author == null)
            {
                logger.LogWarning("Author with ID {AuthorId} not found", command.Id);
                return Result<DeleteAuthorResponse>.NotFound("Author not found");
            }

            // Verifica se o autor já foi deletado
            if (author.IsDeleted)
            {
                logger.LogWarning("Author with ID {AuthorId} is already deleted", command.Id);
                return Result<DeleteAuthorResponse>.Conflict("Author is already deleted");
            }

            // Verifica se o autor tem livros publicados (não deletados)
            if (await repository.HasPublishedBooksAsync(command.Id, cancellationToken))
            {
                logger.LogWarning("Cannot delete author {AuthorId} because they have published books", command.Id);
                return Result<DeleteAuthorResponse>.Conflict("Cannot delete author with published books. Delete the books first.");
            }

            // Realiza soft delete
            var deletedAuthor = await repository.SoftDeleteAsync(author, cancellationToken);

            var response = new DeleteAuthorResponse(
                Id: deletedAuthor.Id,
                Name: deletedAuthor.Name,
                DeletedAt: deletedAuthor.DeletedAt!.Value,
                DeletedBy: deletedAuthor.DeletedBy
            );

            logger.LogInformation("Author soft deleted successfully with ID: {AuthorId}", deletedAuthor.Id);
            return Result<DeleteAuthorResponse>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error soft deleting author with ID: {AuthorId}", command.Id);
            return Result<DeleteAuthorResponse>.Failure("An error occurred while deleting the author");
        }
    }
}
