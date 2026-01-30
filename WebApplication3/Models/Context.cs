namespace WebApplication.Models;

using Microsoft.EntityFrameworkCore;

public class Context : DbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CommonSettingModel>().HasData(
            new CommonSettingModel
            {
                Id = 1,
                AutomaticalyRunNextCalculation = true,
                BackgroundColor = "#FFFFFF",
                CursorVisible = true,
                PrimaryColor = "#0000FF",
                TextColor = "#000000",
                WindowTitle = "web calculator"
            }
               );
        modelBuilder.Entity<ValidationErrorSettingEntity>().HasData(
            new ValidationErrorSettingEntity
            {
                Id = 1,
                MessageColor = "#000000",
                TargetCharColor = "#eb0909",
                StringBeforeColor = "#07b31b"
            }
            );
        modelBuilder.Entity<SessionModel>().HasMany(s => s.Computations);

        modelBuilder.Entity<SessionModel>().HasIndex(s => s.Name).IsUnique();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=CalculatorDb;Trusted_Connection=True;");
        }
    }


    public Context(DbContextOptions<Context> options)
        : base(options)
    {
    }
    public DbSet<ComputationModel> ComputationResults { get; set; } = null!;
    public DbSet<SessionModel> Sessions { get; set; } = null!;
    public DbSet<CommonSettingModel> CommonSettings { get; set; } = null!;
    public DbSet<SeparatorSettingEntity> SeparatorSettings { get; set; } = null!;
    public DbSet<ValidationErrorSettingEntity> ValidationErrorSettings { get; set; } = null!;
    public DbSet<SchemaModel> Schemas { get; set; } = null!;
}
