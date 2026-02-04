using Logging;
using Microsoft.EntityFrameworkCore;
using WebApplication.AutoMappers;
using WebApplication.Models;


namespace WebApplication;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddDbContext<Context>(opt => opt.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")));
        builder.Services.AddAutoMapper(typeof(ComputationProfile));
        builder.Services.AddAutoMapper(typeof(SessionModelProfile));
        
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AngularDev",
                policy =>
                {
                    policy
                        .WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
        });
        //builder.Services.AddSingleton<IAppLogger, Logger>();
        var app = builder.Build();

        // Configure the HTTP request pipeline.

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.UseCors("AngularDev");
        app.MapControllers();

        app.Run();
    }
}
