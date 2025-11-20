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

namespace BookAPP.Features.Authors
{
    public class AuthorDeleteRequest: Request, IRequest<CommandResponse> { }
    public class AuthorDeleteHandler : Service<Author>, IRequestHandler<AuthorDeleteRequest, CommandResponse>
    {


        public AuthorDeleteHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(AuthorDeleteRequest request, CancellationToken cancellationToken)
        {
            var entity = await Query(false)
                .Include(a=>a.Books)
                .SingleOrDefaultAsync(Author => Author.Id == request.Id, cancellationToken);

            if (entity == null)
            {
                return Error("Author not found");
            }


            // Make Autors Book ID null
            foreach (var book in entity.Books)
            {
                book.AuthorId = null;
            }


            Delete(entity);
            return Success("Author is deleted", entity.Id);
        }
    }
}
