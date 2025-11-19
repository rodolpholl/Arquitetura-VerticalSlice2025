using BookStore.Domain.Common;
using Cortex.Mediator.Commands;
using System.Text.Json.Serialization;

namespace BookStore.Catalog.Features.Authors.EditAuthor;

public record EditAuthorCommand : ICommand<Result<EditAuthorResponse>>
{
    [JsonIgnore]
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Biography { get; init; }
    public DateTime? BirthDate { get; init; }
    public string? Nationality { get; init; }
}
