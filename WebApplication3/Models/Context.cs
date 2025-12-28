namespace WebApplication.Models;

using Microsoft.EntityFrameworkCore;

public class Context : DbContext
{
    public Context(DbContextOptions<Context> options)
        : base(options)
    {
    }
    public DbSet<ResultEntity> Results { get; set; } = null!;
}
