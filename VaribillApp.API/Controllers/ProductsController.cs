using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VaribillApp.API.Models;

namespace VaribillApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly VaribillDbContext _context;

        public ProductsController(VaribillDbContext context)
        {
            _context = context;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            // Eagerly load the ProductType relationship so category names show up in JSON
            return await _context.Products
                .Include(p => p.ProductType)
                .ToListAsync();
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductType)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return product;
        }

        // POST: api/Products
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            // 1. Validate that the referenced ProductTypeId actually exists in the DB
            var typeExists = await _context.ProductTypes.AnyAsync(pt => pt.Id == product.ProductTypeId);
            if (!typeExists)
            {
                return BadRequest("The selected Product Category does not exist.");
            }

            // 2. Clear any nested object to prevent EF Core from trying to re-create the category
            product.ProductType = null;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // 3. Load the relation details before returning to client so the UI shows the category name
            await _context.Entry(product).Reference(p => p.ProductType).LoadAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        // PUT: api/Products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest("Product ID mismatch.");
            }

            // 1. Validate that the category exists
            var typeExists = await _context.ProductTypes.AnyAsync(pt => pt.Id == product.ProductTypeId);
            if (!typeExists)
            {
                return BadRequest("The selected Product Category does not exist.");
            }

            // 2. Clear navigation property to prevent mapping issues
            product.ProductType = null;

            _context.Entry(product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}