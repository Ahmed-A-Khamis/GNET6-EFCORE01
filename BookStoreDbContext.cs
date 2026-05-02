using GNET6_EFCORE01.Models;
using Microsoft.EntityFrameworkCore;

namespace GNET6_EFCORE01
{
    public class BookStoreDbContext : DbContext
    {
        public BookStoreDbContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.;database=bookStoreDb;trusted_connection=true;trustServerCertificate=true;");

        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
