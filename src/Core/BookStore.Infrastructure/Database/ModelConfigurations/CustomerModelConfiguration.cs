using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Database.ModelConfigurations;

public class CustomerModelConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        // Tabela
        builder.ToTable("Customers", "dbo");

        // Chave primária
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // Propriedades específicas (ValueObjects são configurados automaticamente)
        builder.Property(e => e.Name)
            .HasMaxLength(200)
            .IsRequired()
            .HasComment("Nome completo do cliente");

        builder.Property(e => e.Address)
            .HasMaxLength(500)
            .IsRequired(false)
            .HasComment("Endereço completo do cliente");

        // Índices específicos adicionais (além dos automáticos de ValueObjects)
        builder.HasIndex(e => e.Name)
            .HasDatabaseName("IX_Customers_Name");

        // Relacionamentos
        builder.HasMany(e => e.Sales)
            .WithOne(e => e.Customer)
            .HasForeignKey(e => e.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
            
        // Ignora propriedades calculadas que não devem ser mapeadas
        builder.Ignore(e => e.HasCPF);
        builder.Ignore(e => e.HasPhone);
        builder.Ignore(e => e.HasMobilePhone);
        builder.Ignore(e => e.HasLandlinePhone);
        builder.Ignore(e => e.FormattedCPF);
        builder.Ignore(e => e.FormattedPhone);
        builder.Ignore(e => e.InternationalPhone);
    }
}

