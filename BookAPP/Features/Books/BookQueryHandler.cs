using BookAPP.Domain;
using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookAPP.Features.Books
{

    public class BookQueryRequest: Request, IRequest<IQueryable<BookQueryResponse>>
    {

    }

    public class BookQueryResponse: Response
    {
        public string Name { get; set; }
        public short? NumberOfPages { get; set; }
        public DateTime PublishDate { get; set; }
        public decimal Price { get; set; }
        public bool IsTopSeller { get; set; }

        public string AuthorFullName { get; set; }

        public List<string> Genres { get; set; }

    }
    public class BookQueryHandler : Service<Book>, IRequestHandler<BookQueryRequest, IQueryable<BookQueryResponse>>
    {
        public BookQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Book> Query(bool isNoTracking = true)
        {
            // u: User entity delegate, ur: UserRole entity delegate
            return base.Query(isNoTracking) // will return Users DbSet
                .Include(b => b.Author) // will include the relational Group data
                .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre); // will first include the relational UserRoles then Role data

        }

        public Task<IQueryable<BookQueryResponse>> Handle(BookQueryRequest request, CancellationToken cancellationToken)
        {
            var entityQuery = Query().Select(b => new BookQueryResponse
            {
                Id = b.Id, 

                Name = b.Name,
                NumberOfPages = b.NumberOfPages,
                PublishDate = b.PublishDate,
                Price = b.Price,
                IsTopSeller = b.IsTopSeller,

                AuthorFullName = b.Author.FirstName + " " + b.Author.LastName,

                Genres = b.BookGenres
                           .Select(bg => bg.Genre.Name)
                           .ToList()
            });

            return Task.FromResult(entityQuery);
        }

    }
}
