using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookAPP.Domain
{
    public  class BooksDb :DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<BookGenre> BookGenres { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Author> Author { get; set; }

        public BooksDb(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Author>()
                .HasIndex(a => new { a.FirstName, a.LastName })
                .IsUnique();

            // Genre name unique
            modelBuilder.Entity<Genre>()
                .HasIndex(g => g.Name)
                .IsUnique();

            // BOOK → AUTHOR (one-to-many)
            modelBuilder.Entity<Book>()
                .HasOne(book => book.Author)
                .WithMany(author => author.Books)
                .HasForeignKey(book => book.AuthorId)
                .OnDelete(DeleteBehavior.NoAction);

            //// BOOK → GENRE (many-to-many) via BookGenre
            //modelBuilder.Entity<BookGenre>()
            //    .HasKey(bg => new { bg.BookId, bg.GenreId }); 


            modelBuilder.Entity<BookGenre>()
                .HasOne(bg => bg.Book)
                .WithMany(book => book.BookGenres)
                .HasForeignKey(bg => bg.BookId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<BookGenre>()
                .HasOne(bg => bg.Genre)
                .WithMany(genre => genre.BookGenres)
                .HasForeignKey(bg => bg.GenreId)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }
}
