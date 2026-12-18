# EF Core vs. Npgsql

## Overview

**Entity Framework Core (EF Core)** and **Npgsql** work together when a
C# application uses PostgreSQL, but they have different
responsibilities.

-   **EF Core** is the Object-Relational Mapper (ORM). It provides the
    general functionality that lets a .NET application work with
    database data through C# objects and LINQ.
-   **Npgsql** is the PostgreSQL provider for EF Core. It supplies the
    PostgreSQL-specific functionality needed for EF Core to communicate
    with a PostgreSQL database.

A simple way to remember the relationship:

> EF Core provides the ORM functionality, Npgsql connects EF Core to
> PostgreSQL, and PostgreSQL executes the SQL commands.

## 1. Microsoft.EntityFrameworkCore

`Microsoft.EntityFrameworkCore` is the core EF Core package.

It provides general ORM functionality, including:

-   **`DbContext`** --- represents a session with the database and
    coordinates database operations.
-   **`DbSet<TEntity>`** --- represents a set of entities, commonly
    mapped to a database table.
-   **LINQ queries** --- lets you query data using C# expressions.
-   **Change tracking** --- keeps track of changes made to entities.
-   **`SaveChanges()` / `SaveChangesAsync()`** --- saves tracked changes
    to the database.
-   **Entity mapping and relationships** --- describes how C# entity
    types relate to database tables and relationships.

For example:

``` csharp
var user = await context.Users
    .Where(u => u.Id == 1)
    .FirstOrDefaultAsync();
```

EF Core understands the query in terms of your C# entity model and LINQ
expression. It works with the configured database provider to turn that
query into a database-specific command.

**In short:** EF Core gives your application the general ORM tools for
working with database data through C# objects.

## 2. Npgsql.EntityFrameworkCore.PostgreSQL

`Npgsql.EntityFrameworkCore.PostgreSQL` is the PostgreSQL database
provider for EF Core.

EF Core is designed to work with different database systems. Each
database has its own SQL dialect, data types, and database-specific
features. EF Core relies on a provider to handle those differences.

Npgsql provides PostgreSQL-specific support, including:

-   Generating SQL that PostgreSQL understands.
-   Mapping .NET types to PostgreSQL data types.
-   Supporting PostgreSQL-specific features.
-   Sending database commands to PostgreSQL and handling the
    communication.

For example, Npgsql adds the `UseNpgsql()` configuration method:

``` csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
});
```

This tells EF Core to use PostgreSQL through the Npgsql provider.

**In short:** Npgsql is the provider that makes EF Core work with
PostgreSQL.

## 3. How they work together

Suppose your application needs to retrieve the user whose ID is `1`.

``` csharp
var user = await context.Users
    .Where(u => u.Id == 1)
    .FirstOrDefaultAsync();
```

The general flow is:

1.  **Your C# application** expresses the operation using EF Core's APIs
    and LINQ.
2.  **EF Core and the Npgsql provider work together** to translate the
    query into a PostgreSQL-compatible SQL command.
3.  **Npgsql** handles the provider-specific database communication and
    sends the command to PostgreSQL.
4.  **PostgreSQL** executes the SQL and returns the result.
5.  **Npgsql and EF Core** process the returned data, and EF Core
    materializes it as a C# object.

A simplified SQL statement for this query might look like:

``` sql
SELECT *
FROM users
WHERE id = 1
LIMIT 1;
```

The exact SQL can vary depending on the model, query, and provider
version.

### Simplified flow

``` text
C# application
      |
      | C# entities and LINQ query
      v
EF Core
      |
      | Works with the provider to produce a database command
      v
Npgsql (PostgreSQL provider)
      |
      | Sends the command and handles communication
      v
PostgreSQL
      |
      | Executes SQL and returns data
      v
Npgsql and EF Core
      |
      | Returned data is mapped to C# objects
      v
C# application
```

## 4. Main differences

  -----------------------------------------------------------------------
  Area                    EF Core                 Npgsql
  ----------------------- ----------------------- -----------------------
  What it is              ORM framework           PostgreSQL provider for
                                                  EF Core

  Main responsibility     Provides general        Provides
                          object-relational       PostgreSQL-specific
                          mapping and database    database support
                          APIs                    

  Queries                 Provides LINQ query     Helps translate queries
                          functionality           into
                                                  PostgreSQL-compatible
                                                  SQL

  Database types          Provides general        Supplies
                          type-mapping            PostgreSQL-specific
                          infrastructure          type mappings

  Database communication  Coordinates operations  Handles
                          through a provider      PostgreSQL-specific
                                                  communication

  Database support        Works with different    Specifically targets
                          databases through       PostgreSQL
                          providers               
  -----------------------------------------------------------------------

## 5. Why do we need both?

EF Core is not itself a PostgreSQL driver or a PostgreSQL-specific
provider. It provides the common ORM functionality, while Npgsql
supplies the PostgreSQL-specific implementation.

If you were using SQL Server instead, you would use the SQL Server
provider:

``` bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

For PostgreSQL, you use:

``` bash
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

The EF Core APIs can remain largely familiar, while the configured
provider changes to match the database system.

## Key takeaway

Remember these three responsibilities:

-   **EF Core:** Provides the ORM functionality that lets C#
    applications work with database data through objects and LINQ.
-   **Npgsql:** Provides PostgreSQL-specific SQL generation, type
    mapping, and communication for EF Core.
-   **PostgreSQL:** Receives and executes SQL commands, then returns the
    results.

**EF Core is the ORM; Npgsql is the PostgreSQL provider for that ORM.**
