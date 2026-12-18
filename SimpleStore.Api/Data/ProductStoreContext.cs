using System;
using Microsoft.EntityFrameworkCore;
using SimpleStore.Api.Models;
namespace SimpleStore.Api.Data;

// this act as DB context, represents a session between a API and the database
// it allows querying and saving data to the database
// a combination of the Unit of Work and Repository patterns
public class SimpleStoreContext(DbContextOptions<SimpleStoreContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Tag> Tags => Set<Tag>();
}
