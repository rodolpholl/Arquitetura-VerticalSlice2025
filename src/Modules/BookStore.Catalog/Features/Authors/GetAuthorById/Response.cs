namespace BookStore.Catalog.Features.Authors.GetAuthorById;

public record GetAuthorByIdResponse(
    int Id,
    string Name,
    string? Biography,
    DateTime? BirthDate,
    string? Nationality,
    int Age,
    bool HasBiography,
    bool HasNationality,
    int BooksCount,
    bool HasPublishedBooks,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string? CreatedBy,
    string? UpdatedBy
);

