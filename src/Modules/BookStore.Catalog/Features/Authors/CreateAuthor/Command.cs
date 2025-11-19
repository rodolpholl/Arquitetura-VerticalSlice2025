using BookStore.Domain.Common;
using Cortex.Mediator.Commands;

namespace BookStore.Catalog.Features.Authors.CreateAuthor;

public record CreateAuthorCommand : ICommand<Result<CreateAuthorResponse>>
{
    public string Name { get; init; } = string.Empty;
    public string? Biography { get; init; }
    public DateTime? BirthDate { get; init; }
    public string? Nationality { get; init; }
}

