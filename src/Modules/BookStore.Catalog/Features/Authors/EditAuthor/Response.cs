namespace BookStore.Catalog.Features.Authors.EditAuthor
{
    public record EditAuthorResponse(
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
}
