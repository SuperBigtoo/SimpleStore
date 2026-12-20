using System.ComponentModel.DataAnnotations;

namespace SimpleStore.Api.Dtos;

public record class UpdateProductDto(
    [Required][StringLength(50)] string Name,
    [Range(1, 1000)] decimal Price,
    [Range(1, 20)] int TagId,
    DateOnly ReleaseDate
);
