using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using VideoGameStoreAPI.Data;
using VideoGameStoreAPI.Repositories; // Added to access repository interfaces/classes

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------
// 1. Add Database Context
// ---------------------------------------------------------
builder.Services.AddDbContext<VideoGameStoreDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------------------------------------------------------
// 2. Register Repositories for Dependency Injection
// ---------------------------------------------------------
// Register the generic repository for all models
builder.Services.AddScoped(typeof(IUserRepository), typeof(UserRepository));

// Register the specific user repository
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Add services to the container.
builder.Services.AddControllers();  
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();  

var app = builder.Build();  

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())  
{
    app.MapOpenApi();  
    app.MapScalarApiReference();  

    // ---------------------------------------------------------
    // 3. Apply Migrations and Seed Database (Development Only)
    // ---------------------------------------------------------
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<VideoGameStoreDBContext>();

            // Migrate() will create the database if it doesn't exist 
            // and apply any pending migrations.
            context.Database.Migrate();

            // Execute the database seeder
            DatabaseSeeder.Seed(context);
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while migrating or seeding the database.");
        }
    }
}

app.UseHttpsRedirection();  

app.UseAuthorization();  

app.MapControllers();  

app.Run();  