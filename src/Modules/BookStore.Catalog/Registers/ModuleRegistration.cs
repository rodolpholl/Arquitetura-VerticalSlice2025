using BookStore.Catalog.Features.Authors.CreateAuthor;
using BookStore.Catalog.Features.Authors.DeleteAuthor;
using BookStore.Catalog.Features.Authors.EditAuthor;
using BookStore.Catalog.Features.Authors.GetAuthorById;
using BookStore.Catalog.Features.Authors.ListAuthors;
using BookStore.Catalog.Features.Books.CreateBook;
using BookStore.Infrastructure.Extensions;
using Cortex.Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Catalog.Registers;

public static class ModuleRegistration
{
    public static IServiceCollection RegisterCatalogModule(this IServiceCollection services)
    {
        // Registra o Cortex.Mediator
        services.AddScoped<IMediator, Mediator>();
        
        // Registra os repositórios do módulo
        // Authors
        services.AddScoped<CreateAuthorRepository>();
        services.AddScoped<GetAuthorByIdRepository>();
        services.AddScoped<EditAuthorRepository>();
        services.AddScoped<DeleteAuthorRepository>();
        services.AddScoped<ListAuthorsRepository>();
        
        // Books
        services.AddScoped<CreateBookRepository>();
        
        // 🎯 AUTO-DESCOBERTA: Registra automaticamente TODOS os handlers e validators do módulo Catalog
        // Isso encontrará:
        // - Todos os ICommandHandler<,> (ex: CreateAuthorHandler, CreateBookHandler, EditAuthorHandler, DeleteAuthorHandler, etc.)
        // - Todos os IQueryHandler<,> (ex: GetAuthorByIdHandler, ListAuthorsHandler, etc.)
        // - Todos os IValidator<> (ex: CreateAuthorCommandValidator, CreateBookCommandValidator, EditAuthorCommandValidator, ListAuthorsQueryValidator, etc.)
        // E aplicará automaticamente os decorators de Logging e Validation
        services.AddMediatorsFromAssemblies(
            enableValidation: true,
            enableLogging: true,
            typeof(CreateAuthorCommand).Assembly  // Assembly do módulo Catalog
        );

        return services;
    }
}

