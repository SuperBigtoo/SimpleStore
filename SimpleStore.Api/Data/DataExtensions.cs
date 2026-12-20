using System;
using Microsoft.EntityFrameworkCore;
using SimpleStore.Api.Models;

namespace SimpleStore.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var DbContext = scope.ServiceProvider
            .GetRequiredService<SimpleStoreContext>();
        DbContext.Database.Migrate();
    }

    public static void AddSimpleStoreDb(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("SimpleStore");

        // Use DbContext as a scoped to ensures that a new instance of DbContext is created per request

        builder.Services.AddSqlite<SimpleStoreContext>(
            connectionString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<Tag>().Any())
                {
                    context.Set<Tag>().AddRange(
                        new Tag { Name = "Silly" },
                        new Tag { Name = "King"},
                        new Tag { Name = "Queen" }
                    );

                    context.SaveChanges();
                }
            })
        );
    }
}