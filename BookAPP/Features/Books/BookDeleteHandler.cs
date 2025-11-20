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
    public class BookDeleteRequest : Request, IRequest<CommandResponse>
    {

    }
    public class BookDeleteHandler : Service<Book>, IRequestHandler<BookDeleteRequest,CommandResponse>
    {
        protected override IQueryable<Book> Query(bool isNoTracking = true)
        {
            return base.Query(isNoTracking);
        }
        public BookDeleteHandler(DbContext db) : base(db)
        {
        }   
        
        public async Task<CommandResponse> Handle(BookDeleteRequest request, CancellationToken cancellationToken)
        {

            var entity = await Query(false).SingleOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
            if (entity is null)
                return Error("Book not found");

            var bookGenres = Query<BookGenre>()
                .Where(bg => bg.BookId == request.Id)
                .ToList();

            if (bookGenres.Count > 0)
                Delete(bookGenres);   

            Delete(entity);

            return Success("Book deleted successfully", entity.Id);
        }
    }
}
