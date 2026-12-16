using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using MovieApi.Extensions;
using MovieApi.Middleware;
using MovieContracts;
using MovieCore.DomainContracts;
using MovieData;
using MovieData.Repositories;
using MovieServices;

namespace MovieApi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("MovieContext") ?? throw new InvalidOperationException("Connection string 'MovieContext' not found.");

            builder.Services.AddDbContext<MovieContext>(options => options.UseSqlServer(connectionString));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();

            // Add services to the container.

            builder.Services.AddControllers(options => options.ReturnHttpNotAcceptable = true)
                .AddApplicationPart(typeof(MoviePresentation.AssemblyReference).Assembly);
            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Movie API",
                    Version = "v1",
                    Description = "Original version. GET /movies returns all movies as a plain list. Kept for existing clients."
                });

                options.SwaggerDoc("v2", new OpenApiInfo
                {
                    Title = "Movie API",
                    Version = "v2",
                    Description = "Current version. GET /movies returns movies one page at a time, with data and paging metadata (meta). Use this version for new clients."
                });

                // Read XML comments from the projects that contain controllers and DTOs
                options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "MoviePresentation.xml"), includeControllerXmlComments: true);
                options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "MovieCore.xml"));
            });

            var app = builder.Build();

            app.Logger.LogInformation("Running in environment: {EnvironmentName}", app.Environment.EnvironmentName);

            app.UseExceptionHandler();
            app.UseStatusCodePages();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Movie API v1");
                    options.SwaggerEndpoint("/swagger/v2/swagger.json", "Movie API v2");
                });

                await app.SeedData();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }
    }
}
