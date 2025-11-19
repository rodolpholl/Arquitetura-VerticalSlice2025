using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Database.ModelConfigurations
{
    public class AuthorModelConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            // Tabela
            builder.ToTable("Authors", "dbo");

            // Chave primária
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            // Propriedades
            builder.Property(e => e.Name)
                .HasMaxLength(200)
                .IsRequired()
                .HasComment("Nome do autor");

            builder.Property(e => e.Biography)
                .HasMaxLength(2000)
                .IsRequired(false)
                .HasComment("Biografia do autor");

            builder.Property(e => e.BirthDate)
                .HasColumnType("date")
                .IsRequired(false)
                .HasComment("Data de nascimento do autor");

            builder.Property(e => e.Nationality)
                .HasMaxLength(100)
                .IsRequired(false)
                .HasComment("Nacionalidade do autor");

            // Índices específicos
            builder.HasIndex(e => e.Name)
                .HasDatabaseName("IX_Authors_Name");

            builder.HasIndex(e => e.Nationality)
                .HasDatabaseName("IX_Authors_Nationality");

            // Relacionamentos
            builder.HasMany(e => e.Books)
                .WithOne(e => e.Author)
                .HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Ignora propriedades calculadas que não devem ser mapeadas
            builder.Ignore(e => e.HasBirthDate);
            builder.Ignore(e => e.HasBiography);
            builder.Ignore(e => e.HasNationality);
            builder.Ignore(e => e.Age);
            builder.Ignore(e => e.IsAlive);
            builder.Ignore(e => e.BooksCount);
            builder.Ignore(e => e.HasPublishedBooks);
        }
    }
}
