using Microsoft.EntityFrameworkCore;
using ODataProduct.Db.Models;

namespace ODataProduct
{
    public class MyWorldDbContext : DbContext
    {
        public MyWorldDbContext(DbContextOptions<MyWorldDbContext> options) : base(options)
        {
            
        }
        public DbSet<Gadgets> Gadgets { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.LogTo(Console.WriteLine);
        }
    }
}
