using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsMicroService.Models;

namespace ProductsMicroService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductDbContext _context;

        public ProductController(ProductDbContext context)
        {
            _context = context;
        }

        //Get all products
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _context.Products.ToListAsync());

        //Get product by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                return NotFound("Product not found.");
            return Ok(product);
        }

        //Create new product (includes stock)
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] Products product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        //Update product (includes stock update)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Products updatedProduct)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound("Product not found.");

            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            //product.Description = updatedProduct.Description;
            product.Stock = updatedProduct.Stock;  // ✅ Update stock too

            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        //Delete product
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound("Product not found.");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return Ok("Product deleted successfully.");
        }

        //Optional: Decrease stock (used when order is placed)
        [HttpPut("ReduceStock/{id}")]
        public async Task<IActionResult> ReduceStock(int id, [FromQuery] int quantity)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound("Product not found.");

            if (product.Stock < quantity)
                return BadRequest("Not enough stock available.");

            product.Stock -= quantity;
            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            return Ok(product);
        }
    }
}
