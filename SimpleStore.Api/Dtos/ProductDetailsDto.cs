namespace SimpleStore.Api.Dtos;

public record class ProductDetailsDto(
    int Id,
    string Name,
    decimal Price,
    int TagId,
    DateOnly ReleaseDate
);
