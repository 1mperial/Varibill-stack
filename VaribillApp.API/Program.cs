using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using VaribillApp.API.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. If using Controllers (standard API endpoints)
builder.Services.AddControllers()
    .AddJsonOptions(options => {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// 2. If using Minimal APIs (like the app.MapGet("/test-db") route we added)
builder.Services.ConfigureHttpJsonOptions(options => {
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register the SQL Server provider for normal environments. When running integration
// tests we set the environment to "Testing" and register an In-Memory provider
// from the test host instead. This prevents multiple EF Core providers from
// being registered in the same IServiceProvider.
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<VaribillDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
}

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Varibill API v1");
        c.RoutePrefix = "swagger"; // Opens Swagger at the root of /swagger
    });
}

app.UseHttpsRedirection();
app.UseDefaultFiles(); 
app.UseStaticFiles();  
app.UseAuthorization();

app.MapControllers();

app.MapGet("/test-db", async (VaribillDbContext db) =>
{
    // 1. Create a Product Type
    var type = new ProductType { Name = "SaaS", Description = "Software as a Service" };
    db.ProductTypes.Add(type);
    await db.SaveChangesAsync();

    // 2. Create a Product associated with it
    var product = new Product
    {
        ProductTypeId = type.Id,
        Name = "Billing Engine Lite",
        Price = 49.99m,
        Description = "Basic metered billing service"
    };
    db.Products.Add(product);
    await db.SaveChangesAsync();

    // 3. Read back
    var products = await db.Products.Include(p => p.ProductType).ToListAsync();

    return Results.Ok(products);
});

app.Run();

public partial class Program { }
