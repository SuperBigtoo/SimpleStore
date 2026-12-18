using System;
using Microsoft.EntityFrameworkCore;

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
}