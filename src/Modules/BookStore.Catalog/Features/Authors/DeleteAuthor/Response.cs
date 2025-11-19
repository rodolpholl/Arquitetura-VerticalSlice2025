namespace BookStore.Catalog.Features.Authors.DeleteAuthor;

public record DeleteAuthorResponse(
    int Id,
    string Name,
    DateTime DeletedAt,
    string? DeletedBy
);
