using Microsoft.EntityFrameworkCore;

namespace Super_Market.Models
{
    public class Super_Market_Context : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        public DbSet<Refund> Refund { get; set; }

        public Super_Market_Context() : base() { }

        public Super_Market_Context(DbContextOptions options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=DESKTOP-VLG5DF9\\SQLEXPRESS;" +
                    "Initial Catalog=Super_Market;" +
                    "Integrated Security=True;" +
                    "Encrypt=False;" +
                    "Trust Server Certificate=True");
            }
        }
    }
}
