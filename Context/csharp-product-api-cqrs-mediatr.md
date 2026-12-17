# Product API: C# + ASP.NET Core + EF Core + CQRS + MediatR

Full source code for a `Product` CRUD API. Converted from the Java Spring Boot version.

- .NET 10, EF Core, PostgreSQL
- MediatR **12.x** (the last free MIT version). MediatR v13+ needs a commercial license (a free Community edition exists for small companies, education, and non-production use, but it needs a registered key).
- FluentValidation for validation
- No AutoMapper (also commercial now). Mapping is done by hand and with `Select` projections.

---

## 1. Solution Layout

```
Shop.sln
src/
  Shop.Domain/          no references
  Shop.Application/     -> Domain
  Shop.Infrastructure/  -> Application
  Shop.Api/             -> Application, Infrastructure
tests/
  Shop.UnitTests/       -> Application, Domain
```

Implicit usings must be enabled (the default in new projects). Each project has a `GlobalUsings.cs` so the files stay short.

### Packages

```bash
# Application
dotnet add src/Shop.Application package MediatR --version 12.4.1
dotnet add src/Shop.Application package FluentValidation
dotnet add src/Shop.Application package FluentValidation.DependencyInjectionExtensions
dotnet add src/Shop.Application package Microsoft.EntityFrameworkCore

# Infrastructure
dotnet add src/Shop.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add src/Shop.Infrastructure package EFCore.NamingConventions

# Api (needed for `dotnet ef`)
dotnet add src/Shop.Api package Microsoft.EntityFrameworkCore.Design
```

---

## 2. Domain (`Shop.Domain`)

### `AuditableEntity.cs`

```csharp
namespace Shop.Domain;

public abstract class AuditableEntity
{
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
}
```

### `Product.cs`

```csharp
namespace Shop.Domain;

public sealed class Product : AuditableEntity
{
    private Product() { }   // for EF Core

    public Product(string sku, string name, string? description, decimal price, int stockQuantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        Sku = sku;
        Update(name, description, price, stockQuantity);
    }

    public long Id { get; private set; }
    public string Sku { get; private set; } = null!;          // identity: never changes
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public uint Version { get; private set; }                 // Postgres xmin, used for concurrency

    public void Update(string name, string? description, decimal price, int stockQuantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        ArgumentOutOfRangeException.ThrowIfNegative(stockQuantity);

        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
    }

    public void ChangePrice(decimal newPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(newPrice);
        Price = newPrice;
    }

    public void AdjustStock(int delta)
    {
        if (StockQuantity + delta < 0)
            throw new InvalidOperationException("Not enough stock");
        StockQuantity += delta;
    }
}
```

---

## 3. Application (`Shop.Application`)

### `GlobalUsings.cs`

```csharp
global using FluentValidation;
global using MediatR;
global using Microsoft.EntityFrameworkCore;
global using Shop.Application.Common;
global using Shop.Domain;
```

### `Common/IApplicationDbContext.cs`

```csharp
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Shop.Application.Common;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
```

### `Common/Exceptions.cs`

```csharp
namespace Shop.Application.Common;

public sealed class NotFoundException(string name, object key)
    : Exception($"{name} {key} not found");

public sealed class DuplicateException(string message) : Exception(message);
```

### `Common/PagedResult.cs`

```csharp
namespace Shop.Application.Common;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
```

### `Common/ValidationBehavior.cs`

Runs before every handler, like a filter in the pipeline.

```csharp
namespace Shop.Application.Common;

public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken)));
        var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();

        if (failures.Count != 0)
            throw new ValidationException(failures);

        return await next();
    }
}
```

### `Products/ProductDtos.cs`

```csharp
namespace Shop.Application.Products;

public sealed record ProductResponse(
    long Id, string Sku, string Name, string? Description,
    decimal Price, int StockQuantity, uint Version,
    DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);

public sealed record ProductSummary(long Id, string Name, decimal Price);

internal static class ProductMappings
{
    public static ProductResponse ToResponse(this Product p) => new(
        p.Id, p.Sku, p.Name, p.Description, p.Price, p.StockQuantity, p.Version, p.CreatedAt, p.UpdatedAt);
}
```

### `Products/CreateProduct.cs`

```csharp
namespace Shop.Application.Products;

public sealed record CreateProductCommand(
    string Sku, string Name, string? Description, decimal Price, int StockQuantity)
    : IRequest<ProductResponse>;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0).PrecisionScale(12, 2, false);
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
    }
}

internal sealed class CreateProductCommandHandler(IApplicationDbContext db)
    : IRequestHandler<CreateProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(CreateProductCommand request, CancellationToken ct)
    {
        if (await db.Products.AnyAsync(p => p.Sku == request.Sku, ct))
            throw new DuplicateException($"Product with SKU '{request.Sku}' already exists");

        var product = new Product(request.Sku, request.Name, request.Description,
            request.Price, request.StockQuantity);

        db.Products.Add(product);
        await db.SaveChangesAsync(ct);   // one SaveChanges = one transaction

        return product.ToResponse();
    }
}
```

### `Products/UpdateProduct.cs`

```csharp
namespace Shop.Application.Products;

public sealed record UpdateProductCommand(
    long Id, string Name, string? Description, decimal Price, int StockQuantity, uint Version)
    : IRequest<ProductResponse>;

public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0).PrecisionScale(12, 2, false);
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
    }
}

internal sealed class UpdateProductCommandHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        // Compare against the version the client saw, not the one we just loaded.
        db.Entry(product).Property(p => p.Version).OriginalValue = request.Version;

        product.Update(request.Name, request.Description, request.Price, request.StockQuantity);
        await db.SaveChangesAsync(ct);   // throws DbUpdateConcurrencyException if the version is stale

        return product.ToResponse();
    }
}
```

### `Products/DeleteProduct.cs`

```csharp
namespace Shop.Application.Products;

public sealed record DeleteProductCommand(long Id) : IRequest;

internal sealed class DeleteProductCommandHandler(IApplicationDbContext db)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken ct)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        db.Products.Remove(product);
        await db.SaveChangesAsync(ct);
    }
}
```

### `Products/GetProductById.cs`

```csharp
namespace Shop.Application.Products;

public sealed record GetProductByIdQuery(long Id) : IRequest<ProductResponse>;

internal sealed class GetProductByIdQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<ProductResponse> Handle(GetProductByIdQuery request, CancellationToken ct)
    {
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        return product.ToResponse();
    }
}
```

### `Products/GetProducts.cs`

```csharp
namespace Shop.Application.Products;

public sealed record GetProductsQuery(int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<ProductSummary>>;

public sealed class GetProductsQueryValidator : AbstractValidator<GetProductsQuery>
{
    public GetProductsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

internal sealed class GetProductsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetProductsQuery, PagedResult<ProductSummary>>
{
    public async Task<PagedResult<ProductSummary>> Handle(GetProductsQuery request, CancellationToken ct)
    {
        var query = db.Products.AsNoTracking();
        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(p => p.Name).ThenBy(p => p.Id)    // ThenBy keeps paging stable
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProductSummary(p.Id, p.Name, p.Price))   // SQL selects only these columns
            .ToListAsync(ct);

        return new PagedResult<ProductSummary>(items, request.Page, request.PageSize, total);
    }
}
```

### `DependencyInjection.cs`

```csharp
using Microsoft.Extensions.DependencyInjection;

namespace Shop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
```

---

## 4. Infrastructure (`Shop.Infrastructure`)

### `GlobalUsings.cs`

```csharp
global using Microsoft.EntityFrameworkCore;
global using Shop.Application.Common;
global using Shop.Domain;
```

### `Persistence/ApplicationDbContext.cs`

```csharp
namespace Shop.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, TimeProvider clock)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.GetUtcNow();

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
                entry.Property(e => e.CreatedAt).CurrentValue = now;

            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Property(e => e.UpdatedAt).CurrentValue = now;
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
```

### `Persistence/Configurations/ProductConfiguration.cs`

```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Shop.Infrastructure.Persistence.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("product", t =>
        {
            t.HasCheckConstraint("ck_product_price", "price >= 0");
            t.HasCheckConstraint("ck_product_stock", "stock_quantity >= 0");
        });

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Sku).HasMaxLength(50).IsRequired();
        builder.HasIndex(p => p.Sku).IsUnique();

        builder.Property(p => p.Name).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(1000);
        builder.Property(p => p.Price).HasPrecision(12, 2);

        builder.Property(p => p.Version).IsRowVersion();   // Npgsql maps this to xmin
    }
}
```

### `DependencyInjection.cs`

```csharp
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shop.Infrastructure.Persistence;

namespace Shop.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(config.GetConnectionString("Default"))
            .UseSnakeCaseNamingConvention());

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        return services;
    }
}
```

---

## 5. Api (`Shop.Api`)

### `GlobalUsings.cs`

```csharp
global using MediatR;
global using Shop.Application.Common;
global using Shop.Application.Products;
```

### `GlobalExceptionHandler.cs`

The equivalent of Spring's `@RestControllerAdvice`.

```csharp
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shop.Application.Common;

namespace Shop.Api;

internal sealed class GlobalExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        ProblemDetails? problem = exception switch
        {
            ValidationException v => new ValidationProblemDetails(
                v.Errors.GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Status = StatusCodes.Status400BadRequest,
                Detail = "Validation failed"
            },
            NotFoundException => new() { Status = StatusCodes.Status404NotFound, Detail = exception.Message },
            DuplicateException => new() { Status = StatusCodes.Status409Conflict, Detail = exception.Message },
            DbUpdateConcurrencyException => new()
            {
                Status = StatusCodes.Status409Conflict,
                Detail = "This record was changed by someone else. Reload and try again."
            },
            // Two requests with the same SKU at the same time: the unique index catches the second one.
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } } => new()
            {
                Status = StatusCodes.Status409Conflict,
                Detail = "A record with the same unique value already exists."
            },
            _ => null
        };

        if (problem is null)
            return false;   // unknown error: falls through to the default 500 response

        context.Response.StatusCode = problem.Status!.Value;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = problem,
            Exception = exception
        });
    }
}
```

### `Controllers/ProductsController.cs`

```csharp
using Microsoft.AspNetCore.Mvc;

namespace Shop.Api.Controllers;

public sealed record UpdateProductRequest(
    string Name, string? Description, decimal Price, int StockQuantity, uint Version);

[ApiController]
[Route("api/v1/products")]
public sealed class ProductsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductSummary>>> GetAll(
        [FromQuery] GetProductsQuery query, CancellationToken ct) =>
        Ok(await sender.Send(query, ct));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ProductResponse>> GetById(long id, CancellationToken ct) =>
        Ok(await sender.Send(new GetProductByIdQuery(id), ct));

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(CreateProductCommand command, CancellationToken ct)
    {
        var created = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);   // 201 + Location header
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ProductResponse>> Update(
        long id, UpdateProductRequest body, CancellationToken ct) =>
        Ok(await sender.Send(
            new UpdateProductCommand(id, body.Name, body.Description, body.Price, body.StockQuantity, body.Version),
            ct));

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await sender.Send(new DeleteProductCommand(id), ct);
        return NoContent();   // 204
    }
}
```

### `Program.cs`

```csharp
using Shop.Api;
using Shop.Application;
using Shop.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

public partial class Program;   // lets integration tests use WebApplicationFactory<Program>
```

### `appsettings.Development.json`

Keep the password out of git. Use `dotnet user-secrets`.

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=shop;Username=postgres"
  }
}
```

---

## 6. Secrets and Migrations

```bash
dotnet user-secrets init --project src/Shop.Api
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=shop;Username=postgres;Password=YOUR_PASSWORD" --project src/Shop.Api

dotnet ef migrations add InitialCreate -p src/Shop.Infrastructure -s src/Shop.Api
dotnet ef database update -p src/Shop.Infrastructure -s src/Shop.Api
```

---

## 7. Tests (`Shop.UnitTests`, xUnit)

Plain `Assert` is used because FluentAssertions went commercial. Shouldly is a free fluent alternative.

```csharp
using Shop.Application.Products;
using Shop.Domain;

namespace Shop.UnitTests;

public class ProductTests
{
    [Fact]
    public void AdjustStock_Throws_WhenResultWouldBeNegative()
    {
        var product = new Product("SKU-1", "Shirt", null, 10m, 2);

        Assert.Throws<InvalidOperationException>(() => product.AdjustStock(-3));
    }

    [Fact]
    public void ChangePrice_Throws_WhenNegative()
    {
        var product = new Product("SKU-1", "Shirt", null, 10m, 2);

        Assert.Throws<ArgumentOutOfRangeException>(() => product.ChangePrice(-1m));
    }
}

public class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    [Fact]
    public void Fails_WhenPriceIsNegative()
    {
        var result = _validator.Validate(new CreateProductCommand("SKU-1", "Shirt", null, -1m, 5));

        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateProductCommand.Price));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Fails_WhenSkuIsBlank(string sku)
    {
        var result = _validator.Validate(new CreateProductCommand(sku, "Shirt", null, 10m, 5));

        Assert.False(result.IsValid);
    }
}
```

Handlers are not unit-tested with mocks. They use `DbContext` directly, and mocking `DbSet` or using EF's in-memory provider gives false confidence (it does not enforce unique indexes, check constraints, or `xmin`). Test handlers with a real PostgreSQL through Testcontainers and `WebApplicationFactory<Program>`.

---

## 8. Java to C# Map

| Java / Spring | C# / ASP.NET Core |
|---|---|
| `@RestController` | `[ApiController]` + `ControllerBase` |
| `ResponseEntity` | `Ok()`, `CreatedAtAction()`, `NoContent()` |
| Service class | MediatR handler (one per use case) |
| `JpaRepository` | `DbContext` / `DbSet<T>` (already a repository + unit of work) |
| `@Transactional` | `SaveChangesAsync` (one call = one transaction) |
| `@Valid` + Bean Validation | FluentValidation + `ValidationBehavior` |
| `@RestControllerAdvice` | `IExceptionHandler` |
| `ProblemDetail` | `ProblemDetails` |
| `@Version` | `IsRowVersion()` (xmin on Postgres) |
| Flyway | EF Core migrations |
| `Clock` | `TimeProvider` |
| Record DTOs | Record DTOs |
| MapStruct | Manual mapping / `Select` projections |

---

## 9. Design Notes

- **No repository on top of EF Core.** `DbContext` already acts as repository and unit of work. The trade-off is that Application references EF Core.
- **No transaction behavior.** One `SaveChangesAsync` call is already one transaction. Add a behavior only when a handler needs several saves in one transaction.
- **Entity with private setters.** Rules live in `Update`, `ChangePrice`, and `AdjustStock`, not in every caller.
- **`AsNoTracking` on reads.** Faster, and avoids accidental updates.
- **SKU check plus unique index.** The `AnyAsync` check gives a friendly error. The unique index is the real protection, and the exception handler turns its error into a 409.
- **Version in the response and update request.** The client sends back the version it saw. This is what makes optimistic concurrency work across edit sessions.
- **CQRS here is the light kind.** Reads and writes are separate classes, but they share one database and one model.
