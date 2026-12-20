using System;

namespace SimpleStore.Api.Models;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    
    // foreign key to Tag (1:m / T:P)
    public int TagId { get; set; }
    public Tag? Tag { get; set; }
    public DateOnly ReleaseDate { get; set; }
}
