using ELibrary.Models;
using Microsoft.EntityFrameworkCore;


namespace ELibrary
{

    public class AppContext : DbContext
    {
        // Объекты таблицы Users
        public DbSet<User> Users { get; set; }

        // Объекты таблицы Books
        public DbSet<Book> Books { get; set; }

        // Объекты таблицы Authors
        public DbSet<Author> Authors { get; set; }

        // Объекты таблицы Genres
        public DbSet<Genre> Genres { get; set; }

        // Объекты таблицы UserBooks
        public DbSet<UserBook> UserBooks { get; set; }

        public AppContext()
        {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Первичный ключ для таблицы связи UserBook
            modelBuilder.Entity<UserBook>()
                .HasKey(ub => new { ub.UserId, ub.BookId });
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=KOPACHEV-PC;Database=E_library;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
