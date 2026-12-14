using SimpleStore.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<ProductDto> productDtos = [
    new (1, "Meofq", 9.99m, new DateOnly(2002, 4, 23)),
    new (2, "Tofujq", 5.99m, new DateOnly(2001, 7, 15)),
    new (3, "Somq", 13.99m, new DateOnly(2012, 4, 16))
];

const string GetProductByIdEndPointName = "GetProductById";

// GET: /products
app.MapGet("/products", () => productDtos);

// GET: /products/{id}
app.MapGet("/products/{id}", (int id) => productDtos.Find(
    p => p.Id == id
)).WithName(GetProductByIdEndPointName);

// POST: /products
app.MapPost("/products", (CreateProductDto newProduct) =>
{
    ProductDto product = new(
        productDtos.Count + 1,
        newProduct.Name,
        newProduct.Price,
        newProduct.ReleaseDate
    );

    productDtos.Add(product);

    return Results.CreatedAtRoute(GetProductByIdEndPointName, new {id = product.Id}, product);
});

// PUT: /products/{id}
app.MapPut("/products/{id}", (int id, UpdateProductDto updateProduct) =>
{
    var index = productDtos.FindIndex(p => p.Id == id);

    productDtos[index] = new ProductDto(
        id,
        updateProduct.Name,
        updateProduct.Price,
        updateProduct.ReleaseDate
    );

    return Results.CreatedAtRoute(GetProductByIdEndPointName, new { id }, productDtos[index]);

});

// DELETE: /products/{id}

app.Run();