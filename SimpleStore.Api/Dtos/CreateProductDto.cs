namespace SimpleStore.Api.Dtos;

public record class CreateProductDto(
    string Name,
    decimal Price,
    DateOnly ReleaseDate
);
