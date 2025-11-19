using BookStore.Domain.Common;
using Cortex.Mediator.Commands;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Authors.EditAuthor
{
    public class EditAuthorHandler(EditAuthorRepository repository,
                               ILogger<EditAuthorHandler> logger) : ICommandHandler<EditAuthorCommand, Result<EditAuthorResponse>>
    {
        public async Task<Result<EditAuthorResponse>> Handle(EditAuthorCommand command, CancellationToken cancellationToken)
        {
            logger.LogInformation("Editing author with ID: {AuthorId}", command.Id);

            try
            {
                var existing = await repository.GetByIdAsync(command.Id, cancellationToken);
                if (existing == null)
                {
                    logger.LogWarning("Author with ID {AuthorId} not found", command.Id);
                    return Result<EditAuthorResponse>.NotFound("Author not found");
                }

                // update fields
                existing.Name = command.Name.Trim();
                existing.Biography = string.IsNullOrWhiteSpace(command.Biography) ? null : command.Biography.Trim();
                existing.BirthDate = command.BirthDate;
                existing.Nationality = string.IsNullOrWhiteSpace(command.Nationality) ? null : command.Nationality.Trim();

                var updated = await repository.UpdateAsync(existing, cancellationToken);

                var response = new EditAuthorResponse(
                    updated.Id,
                    updated.Name,
                    updated.Biography,
                    updated.BirthDate,
                    updated.Nationality,
                    updated.Age,
                    updated.HasBiography,
                    updated.CreatedAt,
                    updated.UpdatedAt,
                    updated.CreatedBy,
                    updated.UpdatedBy
                );

                logger.LogInformation("Author updated successfully with ID: {AuthorId}", updated.Id);
                return Result<EditAuthorResponse>.Success(response);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating author with ID: {AuthorId}", command.Id);
                return Result<EditAuthorResponse>.Failure("An error occurred while updating the author");
            }
        }
    }
}
