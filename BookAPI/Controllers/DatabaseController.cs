using BookAPP.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous] // 🔓 Seed endpoint'i public (authentication gerektirmiyor)
    public class DatabaseController : ControllerBase
    {
        private readonly BooksDb _db;
        private readonly IWebHostEnvironment _env;

        public DatabaseController(BooksDb db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpGet, Route("~/api/SeedDb")]
        public IActionResult Seed()
        {
            // 1) Tabloları temizle
            _db.BookGenres.RemoveRange(_db.BookGenres.ToList());
            _db.Books.RemoveRange(_db.Books.ToList());
            _db.Genres.RemoveRange(_db.Genres.ToList());
            _db.Author.RemoveRange(_db.Author.ToList());
            _db.SaveChanges();

            // 2) ID sıfırla
            _db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE SET SEQ=0 WHERE NAME='Books';");
            _db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE SET SEQ=0 WHERE NAME='Authors';");
            _db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE SET SEQ=0 WHERE NAME='Genres';");
            _db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE SET SEQ=0 WHERE NAME='BookGenres';");

            // 3) Authors Seed
            var author1 = new Author { FirstName = "George", LastName = "Orwell" };
            var author2 = new Author { FirstName = "J.K.", LastName = "Rowling" };
            var author3 = new Author { FirstName = "Frank", LastName = "Herbert" };

            _db.Author.AddRange(author1, author2, author3);
            _db.SaveChanges();

            // 4) Genres Seed
            var g1 = new Genre { Name = "Fantasy" };
            var g2 = new Genre { Name = "Sci-Fi" };
            var g3 = new Genre { Name = "Drama" };
            var g4 = new Genre { Name = "Adventure" };

            _db.Genres.AddRange(g1, g2, g3, g4);
            _db.SaveChanges();

            // 5) Books Seed
            var b1 = new Book
            {
                Name = "1984",
                PublishDate = new DateTime(1949, 6, 8),
                NumberOfPages = 328,
                Price = 19.99M,
                IsTopSeller = true,
                AuthorId = author1.Id
            };

            var b2 = new Book
            {
                Name = "Harry Potter and the Philosopher's Stone",
                PublishDate = new DateTime(1997, 6, 26),
                NumberOfPages = 223,
                Price = 24.99M,
                IsTopSeller = true,
                AuthorId = author2.Id
            };

            var b3 = new Book
            {
                Name = "Dune",
                PublishDate = new DateTime(1965, 8, 1),
                NumberOfPages = 412,
                Price = 29.99M,
                IsTopSeller = true,
                AuthorId = author3.Id
            };

            _db.Books.AddRange(b1, b2, b3);
            _db.SaveChanges();

            // 6) BookGenre Seed (Many-to-Many)
            _db.BookGenres.AddRange(
                new BookGenre { BookId = b1.Id, GenreId = g3.Id },
                new BookGenre { BookId = b1.Id, GenreId = g2.Id },

                new BookGenre { BookId = b2.Id, GenreId = g1.Id },
                new BookGenre { BookId = b2.Id, GenreId = g4.Id },

                new BookGenre { BookId = b3.Id, GenreId = g2.Id },
                new BookGenre { BookId = b3.Id, GenreId = g4.Id }
            );

            _db.SaveChanges();

            return Ok("Book database seed successful.");
        }
    }

}
