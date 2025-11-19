namespace BookStore.Catalog.Features.Authors.CreateAuthor;

public record CreateAuthorResponse(
    int Id,
    string Name,
    string? Biography,
    DateTime? BirthDate,
    string? Nationality,
    int Age,
    bool HasBiography,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string? CreatedBy,
    string? UpdatedBy
);
