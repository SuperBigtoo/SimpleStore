namespace SimpleStore.Api.Dtos;

public record class ProductSummaryDto(
    int Id,
    string Name,
    decimal Price,
    string Tag,
    DateOnly ReleaseDate
);
