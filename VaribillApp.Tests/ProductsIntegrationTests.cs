using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VaribillApp.API.Models;
using Xunit;

namespace VaribillApp.Tests
{
    public class ProductsIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly WebApplicationFactory<Program> _factory;

        public ProductsIntegrationTests(WebApplicationFactory<Program> factory)
        {
            // Configure a test server using an In-Memory Database for testing
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");

                builder.ConfigureServices(services =>
                {
                    // Remove all registrations that configure the application's DbContext
                    var descriptors = services.Where(d =>
                            d.ServiceType == typeof(VaribillDbContext) ||
                            d.ServiceType == typeof(DbContextOptions<VaribillDbContext>) ||
                            d.ServiceType == typeof(DbContextOptions))
                        .ToList();

                    foreach (var descriptor in descriptors)
                    {
                        services.Remove(descriptor);
                    }

                    // Add the In-Memory Database provider for tests
                    services.AddDbContext<VaribillDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDatabase");
                    });
                });
            });

            // Seed the test database on the test host before creating the client
            SeedDatabase();
            _client = _factory.CreateClient();
        }

        private void SeedDatabase()
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VaribillDbContext>();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            // Seed a product type which is required by foreign key relation
            var type = new ProductType { Id = 1, Name = "Testing Category" };
            db.ProductTypes.Add(type);
            db.SaveChanges();
        }

        [Fact]
        public async Task AddProduct_CreatesProductAndReturnsCreatedStatusCode()
        {
            // Arrange: Use ProductTypeId = 1 because that is the ID we seeded in SeedDatabase()
            var newProduct = new Product
            {
                Name = "Integration Test Product",
                Price = 56.99m,
                ProductTypeId = 1, // Change 3 to 1
                Description = "Created during integration tests"
            };

            // Act: Post to backend API
            var response = await _client.PostAsJsonAsync("/api/products", newProduct);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var createdProduct = await response.Content.ReadFromJsonAsync<Product>();
            Assert.NotNull(createdProduct);
            Assert.True(createdProduct.Id > 0);
            Assert.Equal("Integration Test Product", createdProduct.Name);
        }

        [Fact]
        public async Task GetProducts_ReturnsSeededProducts()
        {
            // Act
            var response = await _client.GetAsync("/api/products");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var products = await response.Content.ReadFromJsonAsync<List<Product>>();
            Assert.NotNull(products);
        }
    }
}