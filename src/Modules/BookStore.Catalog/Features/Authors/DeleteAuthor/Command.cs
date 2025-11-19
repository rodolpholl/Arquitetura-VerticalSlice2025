using BookStore.Domain.Common;
using Cortex.Mediator.Commands;
using System.Text.Json.Serialization;

namespace BookStore.Catalog.Features.Authors.DeleteAuthor;

public record DeleteAuthorCommand : ICommand<Result<DeleteAuthorResponse>>
{
    [JsonIgnore]
    public int Id { get; init; }
}
