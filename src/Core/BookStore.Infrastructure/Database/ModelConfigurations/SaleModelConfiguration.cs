using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Database.ModelConfigurations;

public class SaleModelConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        // Tabela
        builder.ToTable("Sales", "dbo");

        // Chave primária
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd()
            .HasComment("Identificador único da venda");

        // Propriedades básicas
        builder.Property(e => e.Quantity)
            .IsRequired()
            .HasDefaultValue(1)
            .HasComment("Quantidade de livros vendidos");

        builder.Property(e => e.SaleDate)
            .HasColumnType("datetime2")
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()")
            .HasComment("Data e hora da venda");

        // Foreign Keys
        builder.Property(e => e.CustomerId)
            .IsRequired()
            .HasComment("Identificador do cliente");

        builder.Property(e => e.BookId)
            .IsRequired()
            .HasComment("Identificador do livro vendido");

        // Índices específicos
        builder.HasIndex(e => e.SaleDate)
            .HasDatabaseName("IX_Sales_SaleDate");

        builder.HasIndex(e => e.CustomerId)
            .HasDatabaseName("IX_Sales_CustomerId");

        builder.HasIndex(e => e.BookId)
            .HasDatabaseName("IX_Sales_BookId");

        builder.HasIndex(e => new { e.CustomerId, e.SaleDate })
            .HasDatabaseName("IX_Sales_Customer_SaleDate");

        builder.HasIndex(e => new { e.BookId, e.SaleDate })
            .HasDatabaseName("IX_Sales_Book_SaleDate");

        // Relacionamentos
        builder.HasOne(e => e.Customer)
            .WithMany(e => e.Sales)
            .HasForeignKey(e => e.CustomerId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Sales_Customers");

        builder.HasOne(e => e.Book)
            .WithMany(e => e.Sales)
            .HasForeignKey(e => e.BookId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Sales_Books");
            
        // Ignora propriedades calculadas que não devem ser mapeadas
        builder.Ignore(e => e.IsToday);
        builder.Ignore(e => e.IsThisMonth);
        builder.Ignore(e => e.IsThisYear);
        builder.Ignore(e => e.FormattedUnitPrice);
        builder.Ignore(e => e.FormattedTotalPrice);
        builder.Ignore(e => e.UnitPriceAmount);
        builder.Ignore(e => e.TotalPriceAmount);
        builder.Ignore(e => e.Currency);
        builder.Ignore(e => e.CalculatedTotal);
    }
}

