using DemoMvcApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoMvcApp.Data
{
    public class FirstAPI:DbContext
    {
        public FirstAPI(DbContextOptions<FirstAPI> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "1984", Author = "George Orwell" },
                new Book { Id = 2, Title = "To Kill a Mocking", Author = "Harper Lee" },
                new Book { Id = 3, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" }
                );

        }
       public DbSet<Book> Books { get; set; }
    }
}
