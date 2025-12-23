namespace WebApplication3.Models;

using Microsoft.EntityFrameworkCore;

public class Context : DbContext
{
    public Context(DbContextOptions<Context> options)
        : base(options)
    {
    }

    public DbSet<Result> Results { get; set; } = null!;
}
