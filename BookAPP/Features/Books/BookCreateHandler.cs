using BookAPP.Domain;
using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BookAPP.Features.Books
{

    public class BookCreateRequest: Request, IRequest<CommandResponse>
    {
        [Required, StringLength(175)]
        public string Name { get; set; }

        [Required]
        public int AuthorId { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public DateTime PublishDate { get; set; }

        [Required]
        public bool IsTopSeller { get; set; }

        public short? NumberOfPages { get; set; }

        public List<int> GenreIds { get; set; } = new List<int>();

    }
    public  class BookCreateHandler : Service<Book>, IRequestHandler<BookCreateRequest, CommandResponse>
    {
        public BookCreateHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Book> Query(bool isNoTracking = true)
        {
            return base.Query(isNoTracking).Include(b => b.Author);
        }

        public async Task<CommandResponse> Handle(BookCreateRequest request, CancellationToken cancellationToken)
        {
            if (await Query().AnyAsync(book => book.Name == request.Name.Trim(), cancellationToken))
                return Error("Book with that name exist");


            var entity = new Book
            {
                Name = request.Name.Trim(),
                AuthorId = request.AuthorId,
                Price = request.Price,
                PublishDate = request.PublishDate,
                IsTopSeller = request.IsTopSeller,
                NumberOfPages = request.NumberOfPages
            };
            //if (request.GenreIds != null && request.GenreIds.Any())
            //{
            //    foreach (var genreId in request.GenreIds)
            //    {
            //        entity.BookGenres.Add(new BookGenre
            //        {
            //            GenreId = genreId
            //        });
            //    }
            //}
            entity.BookGenres = request.GenreIds.Select(gId => new BookGenre
            {
                GenreId = gId
            }).ToList();


            Create(entity);
            return Success("Success",entity.Id);
        }
    }

}
