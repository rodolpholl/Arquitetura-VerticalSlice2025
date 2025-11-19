using BookStore.Domain.Common;
using BookStore.Domain.Entities;
using Cortex.Mediator.Commands;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Authors.CreateAuthor;

public class CreateAuthorHandler(CreateAuthorRepository createAuthorRepository,
                                 ILogger<CreateAuthorHandler> logger) :
    ICommandHandler<CreateAuthorCommand, Result<CreateAuthorResponse>>
{
    public async Task<Result<CreateAuthorResponse>> Handle(CreateAuthorCommand command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating author with name: {AuthorName}", command.Name);

        try
        {
            if (await createAuthorRepository.ExistsByNameAsync(command.Name, cancellationToken))
            {
                logger.LogWarning("Author with name {AuthorName} already exists", command.Name);
                return Result<CreateAuthorResponse>.Conflict("An author with this name already exists");
            }

            // Criar entidade
            var author = new Author
            {
                Name = command.Name.Trim(),
                Biography = string.IsNullOrWhiteSpace(command.Biography) ? null : command.Biography.Trim(),
                BirthDate = command.BirthDate,
                Nationality = string.IsNullOrWhiteSpace(command.Nationality) ? null : command.Nationality.Trim()
            };

            // Persistir
            var createdAuthor = await createAuthorRepository.CreateAsync(author, cancellationToken);

            logger.LogInformation("Author created successfully with ID: {AuthorId}", createdAuthor.Id);

            // Mapear para response da feature
            var response = new CreateAuthorResponse(
                Id: createdAuthor.Id,
                Name: createdAuthor.Name,
                Biography: createdAuthor.Biography,
                BirthDate: createdAuthor.BirthDate,
                Nationality: createdAuthor.Nationality,
                Age: createdAuthor.Age,
                HasBiography: createdAuthor.HasBiography,
                CreatedAt: createdAuthor.CreatedAt,
                UpdatedAt: createdAuthor.UpdatedAt,
                CreatedBy: createdAuthor.CreatedBy,
                UpdatedBy: createdAuthor.UpdatedBy
            );

            return Result<CreateAuthorResponse>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating author with name: {AuthorName}", command.Name);
            return Result<CreateAuthorResponse>.Failure("An error occurred while creating the author");
        }
    }
}

