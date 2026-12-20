using Microsoft.EntityFrameworkCore;
using SimpleStore.Api.Data;
using SimpleStore.Api.Dtos;
using SimpleStore.Api.Models;

namespace SimpleStore.Api.Endpoints;

public static class ProductsEndPoints
{
    const string GetProductById_EndPointName = "GetProductById";

    /* private static readonly List<ProductSummaryDto> productDtos = [
        new (1, "Meofq", 9.99m, "Silly",new DateOnly(2002, 4, 23)),
        new (2, "Tofujq", 5.99m, "King",new DateOnly(2001, 7, 15)),
        new (3, "Somq", 13.99m, "Silly",new DateOnly(2012, 4, 16))
    ]; */

    public static void MapProductsEndPoints(this WebApplication app)
    {
        var group = app.MapGroup("/products");

        // GET: /products
        group.MapGet("/", async (SimpleStoreContext dbContext) =>
            await dbContext.Products
                .Include(product => product.Tag)
                .Select(product => new ProductSummaryDto(
                    product.Id,
                    product.Name,
                    product.Price,
                    product.Tag!.Name,
                    product.ReleaseDate
                ))
                .AsNoTracking()
                .ToListAsync());

        // GET: /products/{id}
        group.MapGet("/{id}", async (int id, SimpleStoreContext dbContext) =>
        {
            var product = await dbContext.Products.FindAsync(id);

            return product is null ? Results.NotFound() : Results.Ok(
                new ProductDetailsDto(
                    product.Id,
                    product.Name,
                    product.Price,
                    product.TagId,
                    product.ReleaseDate
                )
            );
        })
        .WithName(GetProductById_EndPointName);

        // POST: /products
        group.MapPost("/", async (CreateProductDto newProduct, SimpleStoreContext dbContext) =>
        {
            Product product = new()
            {
                Name = newProduct.Name,
                Price = newProduct.Price,
                TagId = newProduct.TagId,
                ReleaseDate = newProduct.ReleaseDate
            };

            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync();

            ProductDetailsDto productDto = new(
                product.Id,
                product.Name,
                product.Price,
                product.TagId,
                product.ReleaseDate 
            );

            return Results.CreatedAtRoute(GetProductById_EndPointName, new { id = productDto.Id }, productDto);
        });

        // PUT: /products/{id}
        group.MapPut("/{id}", async (int id, UpdateProductDto updateProduct, SimpleStoreContext dbContext) =>
        {
            var product = await dbContext.Products.FindAsync(id);

            if (product is null)
                return Results.NotFound();

            product.Name = updateProduct.Name;
            product.Price = updateProduct.Price;
            product.TagId = updateProduct.TagId;
            product.ReleaseDate = updateProduct.ReleaseDate;

            await dbContext.SaveChangesAsync();

            ProductDetailsDto productDto = new(
                product.Id,
                product.Name,
                product.Price,
                product.TagId,
                product.ReleaseDate 
            );

            return Results.CreatedAtRoute(GetProductById_EndPointName, new { id }, productDto);

        });

        // DELETE: /products/{id}
        group.MapDelete("/{id}", async (int id, SimpleStoreContext dbContext) =>
        {
            await dbContext.Products
                .Where(p => p.Id == id)
                .ExecuteDeleteAsync();

            return Results.NoContent();
        });
    }
}
