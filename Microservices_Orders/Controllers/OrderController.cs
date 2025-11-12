using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrdersMicroService.Models;
using System.Net.Http.Json;

namespace OrdersMicroService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderDbContext _repo;
        private readonly HttpClient _client;
        private readonly string _productServiceUrl;

        public OrderController(OrderDbContext orderDbContext, IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _repo = orderDbContext;
            _client = httpClientFactory.CreateClient();

            // Product service URL (use your Product Microservice port)
            _productServiceUrl = config["ServiceUrls:ProductService"] ?? "http://localhost:5147";
        }

        //Create Order
        [HttpPost]
        public async Task<IActionResult> CreateOrder(int productId, int quantity)
        {
            try
            {
                // Get product info from Product Microservice
                var product = await _client.GetFromJsonAsync<ProductDto>($"{_productServiceUrl}/api/Product/{productId}");
                if (product == null)
                    return NotFound("Product not available.");

                // Check stock availability
                if (product.Stock < quantity)
                    return BadRequest($"Only {product.Stock} items available in stock.");

                if (product.Stock == 0)
                    return BadRequest("Product is out of stock.");

                // Calculate total price
                var total = product.Price * quantity;

                // Create new order
                var order = new Orders
                {
                    ProductId = productId,
                    Quantity = quantity,
                    TotalAmount = total
                };

                _repo.orders.Add(order);
                await _repo.SaveChangesAsync();

                // Reduce stock in Product Microservice
                await _client.PutAsync($"{_productServiceUrl}/api/Product/ReduceStock/{productId}?quantity={quantity}", null);

                return Ok(order);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, $"Product service not reachable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        //Get All Orders
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _repo.orders.ToListAsync();
            return Ok(orders);
        }

        //Get Order by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _repo.orders.FindAsync(id);
            if (order == null)
                return NotFound("Order not found.");
            return Ok(order);
        }

        //Update Order
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] Orders updatedOrder)
        {
            var order = await _repo.orders.FindAsync(id);
            if (order == null) return NotFound("Order not found.");

            // Get current product info
            var product = await _client.GetFromJsonAsync<ProductDto>($"{_productServiceUrl}/api/Product/{order.ProductId}");
            if (product == null) return NotFound("Product not available.");

            // Calculate quantity difference
            int quantityDiff = updatedOrder.Quantity - order.Quantity;

            if (quantityDiff > 0 && product.Stock < quantityDiff)
                return BadRequest($"Not enough stock. Available: {product.Stock}");

            // Update product stock
            await _client.PutAsync($"{_productServiceUrl}/api/Product/ReduceStock/{product.Id}?quantity={quantityDiff}", null);

            // Update order
            order.Quantity = updatedOrder.Quantity;
            order.TotalAmount = updatedOrder.Quantity * product.Price;

            _repo.orders.Update(order);
            await _repo.SaveChangesAsync();

            return Ok(order);
        }


        //Delete Order
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _repo.orders.FindAsync(id);
            if (order == null)
                return NotFound("Order not found.");

            _repo.orders.Remove(order);
            await _repo.SaveChangesAsync();

            return Ok("Order deleted successfully.");
        }
    }
}
