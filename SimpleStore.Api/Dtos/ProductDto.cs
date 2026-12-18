namespace SimpleStore.Api.Dtos;

public record class ProductDto(
    int Id,
    string Name,
    decimal Price,
    string Tag,
    DateOnly ReleaseDate
);
