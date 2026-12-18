using SimpleStore.Api.Dtos;

namespace SimpleStore.Api.Endpoints;

public static class ProductsEndPoints
{
    const string GetProductByIdEndPointName = "GetProductById";

    private static readonly List<ProductDto> productDtos = [
        new (1, "Meofq", 9.99m, "Silly",new DateOnly(2002, 4, 23)),
        new (2, "Tofujq", 5.99m, "King",new DateOnly(2001, 7, 15)),
        new (3, "Somq", 13.99m, "Silly",new DateOnly(2012, 4, 16))
    ];

    public static void MapProductsEndPoints(this WebApplication app)
    {
        var group = app.MapGroup("/products");

        // GET: /products
        group.MapGet("/", () => productDtos);

        // GET: /products/{id}
        group.MapGet("/{id}", (int id) =>
        {
            var product = productDtos.Find(p => p.Id == id);

            return product is null ? Results.NotFound() : Results.Ok(product);
        })
        .WithName(GetProductByIdEndPointName);

        // POST: /products
        group.MapPost("/", (CreateProductDto newProduct) =>
        {
            ProductDto product = new(
                productDtos.Count + 1,
                newProduct.Name,
                newProduct.Price,
                newProduct.Tag,
                newProduct.ReleaseDate
            );

            productDtos.Add(product);

            return Results.CreatedAtRoute(GetProductByIdEndPointName, new { id = product.Id }, product);
        });

        // PUT: /products/{id}
        group.MapPut("/{id}", (int id, UpdateProductDto updateProduct) =>
        {
            var index = productDtos.FindIndex(p => p.Id == id);

            if (index == -1)
                return Results.NotFound();

            productDtos[index] = new ProductDto(
                id,
                updateProduct.Name,
                updateProduct.Price,
                updateProduct.Tag,
                updateProduct.ReleaseDate
            );

            return Results.CreatedAtRoute(GetProductByIdEndPointName, new { id }, productDtos[index]);

        });

        // DELETE: /products/{id}
        group.MapDelete("/{id}", (int id) =>
        {
            productDtos.RemoveAll(p => p.Id == id);

            return Results.NoContent();
        });
    }
}
