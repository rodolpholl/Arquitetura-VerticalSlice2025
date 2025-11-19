using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Database.ModelConfigurations;

public class BookModelConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        // Tabela
        builder.ToTable("Books", "dbo");

        // Chave primária
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // Propriedades específicas (ValueObjects são configurados automaticamente)
        builder.Property(e => e.Title)
            .HasMaxLength(300)
            .IsRequired()
            .HasComment("Título do livro");

        builder.Property(e => e.Stock)
            .IsRequired()
            .HasDefaultValue(0)
            .HasComment("Quantidade em estoque");

        builder.Property(e => e.PublishedDate)
            .HasColumnType("date")
            .IsRequired(false)
            .HasComment("Data de publicação do livro");

        builder.Property(e => e.Description)
            .HasMaxLength(1000)
            .IsRequired(false)
            .HasComment("Descrição do livro");

        // Foreign Key
        builder.Property(e => e.AuthorId)
            .IsRequired()
            .HasComment("Identificador do autor do livro");

        // Índices específicos adicionais
        builder.HasIndex(e => e.Title)
            .HasDatabaseName("IX_Books_Title");

        builder.HasIndex(e => e.AuthorId)
            .HasDatabaseName("IX_Books_AuthorId");

        builder.HasIndex(e => new { e.AuthorId, e.PublishedDate })
            .HasDatabaseName("IX_Books_Author_PublishedDate");

        // Relacionamentos
        builder.HasOne(e => e.Author)
            .WithMany(e => e.Books)
            .HasForeignKey(e => e.AuthorId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Books_Authors");

        builder.HasMany(e => e.Sales)
            .WithOne(e => e.Book)
            .HasForeignKey(e => e.BookId)
            .OnDelete(DeleteBehavior.Restrict);
            
        // Ignora propriedades calculadas que não devem ser mapeadas
        builder.Ignore(e => e.IsAvailable);
        builder.Ignore(e => e.IsPublished);
        builder.Ignore(e => e.IsNewRelease);
        builder.Ignore(e => e.FormattedISBN);
        builder.Ignore(e => e.FormattedPrice);
    }
}
