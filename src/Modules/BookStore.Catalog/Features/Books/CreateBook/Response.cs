namespace BookStore.Catalog.Features.Books.CreateBook;

public record CreateBookResponse(
    int Id,
    string Title,
    string ISBN,
    decimal Price,
    string Currency,
    int Stock,
    DateTime? PublishedDate,
    string? Description,
    int AuthorId,
    string AuthorName,
    bool IsAvailable,
    bool IsPublished,
    bool IsNewRelease,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string? CreatedBy,
    string? UpdatedBy
);
