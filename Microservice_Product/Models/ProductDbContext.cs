using Microsoft.EntityFrameworkCore;
using ProductsMicroService.Models;
using System.Collections.Generic;

namespace ProductsMicroService.Models
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { }

        public DbSet<Products> Products { get; set; }
    }
}
