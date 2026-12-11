using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TracklistApi.Data;

namespace TracklistApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        var connectionString = builder.Configuration.GetConnectionString("TrackList")
            ?? throw new InvalidOperationException("Hiányzik a ConnectionStrings:TrackList (dotnet user-secrets).");
        builder.Services.AddDbContext<TrackListContext>(options =>
            options.UseMySQL(connectionString));

        builder.Services.AddControllers();
        builder.Services.AddAuthorization();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}