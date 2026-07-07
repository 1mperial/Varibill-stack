using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using VaribillApp.API.Controllers;
using VaribillApp.API.Models;

namespace VaribillApp.Tests
{
    public class ProductsControllerTests
    {
        [Fact]
        public async Task GetProduct_ReturnsNotFound_WhenProductDoesNotExist()
        {
        var options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<VaribillDbContext>()
            .UseInMemoryDatabase(System.Guid.NewGuid().ToString())
            .Options;

        using var context = new VaribillDbContext(options);
        // no seeding -> product absent

        var controller = new ProductsController(context);

        // Act
        var result = await controller.GetProduct(999);

        // Assert
        Assert.IsType<Microsoft.AspNetCore.Mvc.NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteProduct_ReturnsNoContent_WhenProductDeletedSuccessfully()
        {
            // Arrange
            var testProduct = new Product { Id = 1, Name = "Test Product", Price = 10.00m };

            var mockSet = new Mock<DbSet<Product>>();
            mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(testProduct);

            var mockContext = new Mock<VaribillDbContext>();
            mockContext.Setup(c => c.Products).Returns(mockSet.Object);

            var controller = new ProductsController(mockContext.Object);

            // Act
            var result = await controller.DeleteProduct(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
            mockSet.Verify(m => m.Remove(It.IsAny<Product>()), Times.Once);
            mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }
    }
}