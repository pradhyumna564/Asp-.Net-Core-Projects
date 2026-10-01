using System;
using Microsoft.EntityFrameworkCore;
namespace Entities
{
    public class StockMarketDbContext : DbContext
    {
        public DbSet<Buyorder> BuyOrders { get; set; } 
        public DbSet<SellOrder> SellOrders { get; set; } 

        public StockMarketDbContext(DbContextOptions<StockMarketDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Buyorder>().ToTable("BuyOrders");
            modelBuilder.Entity<SellOrder>().ToTable("SellOrders");
        }
    }
}
