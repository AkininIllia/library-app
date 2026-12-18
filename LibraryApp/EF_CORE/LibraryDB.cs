using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.EF_CORE
{
    public class LibraryDB : DbContext
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Genre> Genres { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //const string connectionString = "Server=localhost;Port=3306;Database=library_app;User=root;Password=root;";
            const string connectionString = "Server=***.rds.amazonaws.com;Port=3306;Database=new-library_app;User=***;Password=***;";
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Genre>().ToTable("genres");
            modelBuilder.Entity<Author>().ToTable("authors");
            modelBuilder.Entity<Book>().ToTable("books");
            modelBuilder.Entity<Author>()
                .HasMany(a => a.Books)
                .WithOne(b => b.Author)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Genre>()
                .HasMany(g => g.Books)
                .WithOne(b => b.Genre)
                .HasForeignKey(b => b.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Author>().Property(a => a.FirstName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Author>().Property(a => a.LastName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Genre>().Property(g => g.Name).IsRequired().HasMaxLength(100);

            modelBuilder.Entity<Book>().Property(b => b.Title).IsRequired().HasMaxLength(250);
            modelBuilder.Entity<Book>().Property(b => b.ISBN).HasMaxLength(20);
            modelBuilder.Entity<Book>().HasIndex(b => b.ISBN).IsUnique();
            modelBuilder.Entity<Book>().Property(b => b.IsAvailable).HasDefaultValue(true);

            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FirstName = "Леся", LastName = "Українка", BirthYear = 1871 },
                new Author { Id = 2, FirstName = "Іван", LastName = "Франко", BirthYear = 1856 },
                new Author { Id = 3, FirstName = "Тарас", LastName = "Шевченко", BirthYear = 1814 }
            );

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Поезія" },
                new Genre { Id = 2, Name = "Романи" },
                new Genre { Id = 3, Name = "Драма" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Лісова пісня", PublishYear = 1911, Pages = 144, ISBN = "978-966-03-0001-1", IsAvailable = true, AuthorId = 1, GenreId = 3 },
                new Book { Id = 2, Title = "Камінний господар", PublishYear = 1912, Pages = 160, ISBN = "978-966-03-0002-8", IsAvailable = true, AuthorId = 1, GenreId = 3 },

                new Book { Id = 3, Title = "Захар Беркут", PublishYear = 1883, Pages = 224, ISBN = "978-966-03-0003-5", IsAvailable = true, AuthorId = 2, GenreId = 2 },
                new Book { Id = 4, Title = "Украдене щастя", PublishYear = 1893, Pages = 112, ISBN = "978-966-03-0004-2", IsAvailable = true, AuthorId = 2, GenreId = 3 },

                new Book { Id = 5, Title = "Кобзар", PublishYear = 1840, Pages = 320, ISBN = "978-966-03-0005-9", IsAvailable = true, AuthorId = 3, GenreId = 1 },
                new Book { Id = 6, Title = "Гайдамаки", PublishYear = 1841, Pages = 192, ISBN = "978-966-03-0006-6", IsAvailable = true, AuthorId = 3, GenreId = 1 }
            );
        }
    }
}