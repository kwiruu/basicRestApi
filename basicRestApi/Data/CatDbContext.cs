using Microsoft.EntityFrameworkCore;
using basicRestApi.Models;  // Assuming your Cat model is in Models

namespace basicRestApi.Data;

public class CatDbContext : DbContext
{
    public CatDbContext(DbContextOptions<CatDbContext> options) : base(options) { }

    public DbSet<Cat> CatTable { get; set; }
}