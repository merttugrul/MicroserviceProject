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

namespace BookAPP.Features.Genres
{
    public class GenreDeleteRequest : Request, IRequest<CommandResponse>
    {

    }
    public class GenreDeleteHandler : Service<Genre>, IRequestHandler<GenreDeleteRequest, CommandResponse>
    {
        protected override IQueryable<Genre> Query(bool isNoTracking = true)
        {
            return base.Query(isNoTracking);
        }
        public GenreDeleteHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(GenreDeleteRequest request, CancellationToken cancellationToken)
        {
            var entity = await Query(false).SingleOrDefaultAsync(g => g.Id == request.Id, cancellationToken);
            if (entity is null)
                return Error("Genre not found");

            var bookGenres = Query<BookGenre>()
                .Where(bg => bg.GenreId == request.Id)
                .ToList();

            if (bookGenres.Count > 0)
                Delete(bookGenres);  

            Delete(entity);

            return Success("Genre deleted successfully", entity.Id);
        }
    }
}
