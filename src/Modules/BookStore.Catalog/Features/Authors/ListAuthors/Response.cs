namespace BookStore.Catalog.Features.Authors.ListAuthors;

public record ListAuthorsResponse(
    IEnumerable<AuthorSummary> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);

public record AuthorSummary(
    int Id,
    string Name,
    string? Biography,
    DateTime? BirthDate,
    string? Nationality,
    int Age,
    bool HasBiography,
    DateTime CreatedAt
);
