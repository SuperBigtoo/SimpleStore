namespace SimpleStore.Api.Dtos;

public record class UpdateProductDto(
    string Name,
    decimal Price,
    DateOnly ReleaseDate
);
