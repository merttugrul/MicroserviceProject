using BookAPP.Domain;
using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookAPP.Features.Authors
{

    public class AuthorUpdateRequest : Request, IRequest<CommandResponse>
    {
        [Required, StringLength(175)]

        public string FirstName { get; set; }

        [Required, StringLength(175)]
        public string LastName { get; set; }
        public List<int> BookIds {get; set; }
    }
    public class AuthorUpdateHandler : Service<Author>, IRequestHandler<AuthorUpdateRequest, CommandResponse>
    {

        public AuthorUpdateHandler(DbContext db) : base(db)
        {
        }
        protected override IQueryable<Author> Query(bool isNoTracking = true)
        {
            return base.Query(isNoTracking);
        }

        public async Task<CommandResponse> Handle(AuthorUpdateRequest request, CancellationToken cancellationToken)
        {
            var entity = await Query(false)
                .Include(a => a.Books)
                .SingleOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (entity == null)
                return Error("Author not found");

            entity.FirstName = request.FirstName;
            entity.LastName = request.LastName;
            //Author a eklenen kitabın başka birinde olup olmadığını ve kitabın olup olmadığını kontrol etme kısmı 
            if (request.BookIds != null && request.BookIds.Any())
            {
                foreach (var bookId in request.BookIds)
                {
                    //Author un Book larının çekildiği kısım
                    var book = await Query<Book>()
                        .SingleOrDefaultAsync(b => b.Id == bookId, cancellationToken);

                    //Book un olup olmadığının kontrolü
                    if (book == null)
                        return Error($"Book with id {bookId} not found");

                    //Kitab ın bir yazara atanıp atanmadığı kontrolü 
                    if (book.AuthorId != 0 && book.AuthorId != entity.Id)
                        return Error($"Book {bookId} is already assigned to another author.");

                    if (!entity.Books.Any(b => b.Id == bookId))
                        entity.Books.Add(book);
                }
            }

            Update(entity);
            return Success("Author updated successfully", entity.Id);
        }
    }
}
