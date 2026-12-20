
using Microsoft.EntityFrameworkCore;
using SimpleStore.Api.Data;
using SimpleStore.Api.Dtos;

namespace SimpleStore.Api.Endpoints;

public static class TagEndPoints
{    
    const string GetTagById_EndPointName = "GetTagById";

    public static void MapTagsEndPoints(this WebApplication app)
    {
        var group = app.MapGroup("/tags");

        // GET /tags
        group.MapGet("/", async (SimpleStoreContext dbContext) =>
            await dbContext.Tags
                .Select(t => new TagDto(t.Id, t.Name))
                .AsNoTracking()
                .ToListAsync()
        );

        // GET /tags/{id}
        group.MapGet("/{id}", async (int id, SimpleStoreContext dbContext) =>
        {
            var tag = await dbContext.Tags.FindAsync(id);

            return tag is null ? Results.NotFound() : Results.Ok(new TagDto(tag.Id, tag.Name));
        })
        .WithName(GetTagById_EndPointName);
    }
}
