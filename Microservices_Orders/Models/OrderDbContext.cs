using Microsoft.EntityFrameworkCore;
using OrdersMicroService.Models;
using System.Collections.Generic;

namespace OrdersMicroService.Models
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

        public DbSet<Orders> orders { get; set; }
    }
}
