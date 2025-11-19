using BookStore.Domain.Common;
using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;
using BookStore.Infrastructure.Database.ModelConfigurations;
using BookStore.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Database;

public class BookStoreDbContext : DbContext
{
    public BookStoreDbContext(DbContextOptions<BookStoreDbContext> options) : base(options) { }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ignora value objects - eles não são entidades
        modelBuilder.Ignore<Email>();
        modelBuilder.Ignore<CPF>();
        modelBuilder.Ignore<Phone>();
        modelBuilder.Ignore<ISBN>();
        modelBuilder.Ignore<Money>();
        modelBuilder.Ignore<CurrencyInfo>();

        // Aplicar todas as configurações via extensions
        modelBuilder.ApplyValueObjectConversions();
        modelBuilder.ConfigureDecimalPrecision();
        modelBuilder.ConfigureStringLengths();
        modelBuilder.ConfigureIndexes();
        modelBuilder.ConfigureComments();
        modelBuilder.ConfigureGlobalFilters();
        modelBuilder.ConfigureAuditFields();


        // Aplicar configurações
        modelBuilder.ApplyConfiguration(new AuthorModelConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerModelConfiguration());
        modelBuilder.ApplyConfiguration(new BookModelConfiguration());
        modelBuilder.ApplyConfiguration(new SaleModelConfiguration());

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        UpdateAuditFields();
        return base.SaveChanges();
    }

    private void UpdateAuditFields()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.CreatedBy ??= "system"; // TODO: Implementar contexto de usuário
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedBy ??= "system"; // TODO: Implementar contexto de usuário
                    break;
            }
        }
    }
}

