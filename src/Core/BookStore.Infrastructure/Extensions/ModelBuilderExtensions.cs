using BookStore.Domain.Common;
using BookStore.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Linq.Expressions;

namespace BookStore.Infrastructure.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyValueObjectConversions(this ModelBuilder modelBuilder)
    {
        // Email ValueObject -> string
        var emailConverter = new ValueConverter<Email, string>(
            email => email.Value,
            value => Email.Create(value));

        // CPF ValueObject -> string (sem formatação)
        var cpfConverter = new ValueConverter<CPF, string>(
            cpf => cpf.Value,
            value => CPF.Create(value));

        // Phone ValueObject -> string (sem formatação)
        var phoneConverter = new ValueConverter<Phone, string>(
            phone => phone.Value,
            value => Phone.Create(value));

        // ISBN ValueObject -> string (sem formatação)
        var isbnConverter = new ValueConverter<ISBN, string>(
            isbn => isbn.Value,
            value => ISBN.Create(value));

        // Money ValueObject -> decimal(18,2)
        var moneyConverter = new ValueConverter<Money, decimal>(
            money => money.Amount,
            value => Money.Create(value, "BRL"));

        // Aplicar conversões para todas as entidades
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // Pula value objects - não devem ser mapeados como entidades
            if (entityType.ClrType == typeof(Email) ||
                entityType.ClrType == typeof(CPF) ||
                entityType.ClrType == typeof(Phone) ||
                entityType.ClrType == typeof(ISBN) ||
                entityType.ClrType == typeof(Money))
            {
                continue;
            }

            foreach (var property in entityType.GetProperties())
            {
                // Email conversions
                if (property.ClrType == typeof(Email))
                {
                    property.SetValueConverter(emailConverter);
                    property.SetMaxLength(254);
                }

                // CPF conversions (nullable)
                if (property.ClrType == typeof(CPF))
                {
                    property.SetValueConverter(cpfConverter);
                    property.SetMaxLength(11);
                    property.IsNullable = true;
                }

                // Phone conversions (nullable)
                if (property.ClrType == typeof(Phone))
                {
                    property.SetValueConverter(phoneConverter);
                    property.SetMaxLength(11);
                    property.IsNullable = true;
                }

                // ISBN conversions
                if (property.ClrType == typeof(ISBN))
                {
                    property.SetValueConverter(isbnConverter);
                    property.SetMaxLength(13);
                }

                // Money conversions
                if (property.ClrType == typeof(Money))
                {
                    property.SetValueConverter(moneyConverter);
                    property.SetColumnType("decimal(18,2)");
                }
            }
        }
    }

    public static void ConfigureDecimalPrecision(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?))
                {
                    if (property.GetColumnType() == null)
                    {
                        property.SetColumnType("decimal(18,2)");
                    }
                }
            }
        }
    }

    public static void ConfigureStringLengths(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(string) && property.GetMaxLength() == null)
                {
                    property.SetMaxLength(255);
                }
            }
        }
    }

    public static void ConfigureIndexes(this ModelBuilder modelBuilder)
    {
        // Índices automáticos para ValueObjects comuns
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                var propertyName = property.Name;
                var entityName = entityType.ClrType.Name;

                // Email - sempre único
                if (property.ClrType == typeof(Email))
                {
                    var index = entityType.AddIndex(property);
                    index.IsUnique = true;
                    index.SetDatabaseName($"IX_{entityName}_{propertyName}_Unique");
                }

                // CPF - único quando não nulo
                if (property.ClrType == typeof(CPF))
                {
                    var index = entityType.AddIndex(property);
                    index.IsUnique = true;
                    index.SetFilter($"[{propertyName}] IS NOT NULL");
                    index.SetDatabaseName($"IX_{entityName}_{propertyName}_Unique");
                }

                // ISBN - sempre único
                if (property.ClrType == typeof(ISBN))
                {
                    var index = entityType.AddIndex(property);
                    index.IsUnique = true;
                    index.SetDatabaseName($"IX_{entityName}_{propertyName}_Unique");
                }

                // Phone - índice de performance quando não nulo
                if (property.ClrType == typeof(Phone))
                {
                    var index = entityType.AddIndex(property);
                    index.SetFilter($"[{propertyName}] IS NOT NULL");
                    index.SetDatabaseName($"IX_{entityName}_{propertyName}");
                }

                // Money - índice de performance
                if (property.ClrType == typeof(Money))
                {
                    var index = entityType.AddIndex(property);
                    index.SetDatabaseName($"IX_{entityName}_{propertyName}");
                }
            }
        }
    }

    public static void ConfigureComments(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                var propertyName = property.Name;

                // Comentários automáticos para ValueObjects
                if (property.ClrType == typeof(Email))
                {
                    property.SetComment($"Email do {entityType.ClrType.Name.ToLower()}");
                }

                if (property.ClrType == typeof(CPF))
                {
                    property.SetComment($"CPF do {entityType.ClrType.Name.ToLower()} (apenas números)");
                }

                if (property.ClrType == typeof(Phone))
                {
                    property.SetComment($"Telefone do {entityType.ClrType.Name.ToLower()} (apenas números)");
                }

                if (property.ClrType == typeof(ISBN))
                {
                    property.SetComment($"ISBN do {entityType.ClrType.Name.ToLower()} (sem formatação)");
                }

                if (property.ClrType == typeof(Money))
                {
                    property.SetComment($"Valor monetário em BRL");
                }
            }
        }
    }

    public static void ConfigureGlobalFilters(this ModelBuilder modelBuilder)
    {
        // Aplicar soft delete filter para todas as entidades que herdam de BaseEntity
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var filter = Expression.Lambda(Expression.Not(property), parameter);
                entityType.SetQueryFilter(filter);
            }
        }
    }

    public static void ConfigureAuditFields(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                // CreatedAt
                var createdAtProperty = entityType.FindProperty(nameof(BaseEntity.CreatedAt));
                if (createdAtProperty != null)
                {
                    createdAtProperty.SetColumnType("datetime2");
                    createdAtProperty.SetDefaultValueSql("GETUTCDATE()");
                    createdAtProperty.SetComment("Data de criação do registro");
                }

                // UpdatedAt
                var updatedAtProperty = entityType.FindProperty(nameof(BaseEntity.UpdatedAt));
                if (updatedAtProperty != null)
                {
                    updatedAtProperty.SetColumnType("datetime2");
                    updatedAtProperty.SetComment("Data da última atualização do registro");
                }

                // IsDeleted
                var isDeletedProperty = entityType.FindProperty(nameof(BaseEntity.IsDeleted));
                if (isDeletedProperty != null)
                {
                    isDeletedProperty.SetDefaultValue(false);
                    isDeletedProperty.SetComment("Indica se o registro foi excluído logicamente");
                }

                // DeletedAt
                var deletedAtProperty = entityType.FindProperty(nameof(BaseEntity.DeletedAt));
                if (deletedAtProperty != null)
                {
                    deletedAtProperty.SetColumnType("datetime2");
                    deletedAtProperty.SetComment("Data da exclusão lógica do registro");
                }

                // CreatedBy
                var createdByProperty = entityType.FindProperty(nameof(BaseEntity.CreatedBy));
                if (createdByProperty != null)
                {
                    createdByProperty.SetMaxLength(100);
                    createdByProperty.SetComment("Usuário que criou o registro");
                }

                // UpdatedBy
                var updatedByProperty = entityType.FindProperty(nameof(BaseEntity.UpdatedBy));
                if (updatedByProperty != null)
                {
                    updatedByProperty.SetMaxLength(100);
                    updatedByProperty.SetComment("Usuário que atualizou o registro pela última vez");
                }

                // DeletedBy
                var deletedByProperty = entityType.FindProperty(nameof(BaseEntity.DeletedBy));
                if (deletedByProperty != null)
                {
                    deletedByProperty.SetMaxLength(100);
                    deletedByProperty.SetComment("Usuário que deletou o registro logicamente");
                }
            }
        }
    }
}

