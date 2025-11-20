using BookAPP.Domain;
using BookAPP.Features.Books;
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
    public class AuthorQueryRequest : Request, IRequest<IQueryable<AuthorQueryResponse>>
    {

    }

    public class AuthorQueryResponse : Response
    {
        public string Name { get; set; }
        public List<string> books { get; set; }

    }
    public class AuthorQueryHandler : Service<Author>, IRequestHandler<AuthorQueryRequest, IQueryable<AuthorQueryResponse>>
    {
        public AuthorQueryHandler(DbContext db) : base(db){}

        protected override IQueryable<Author> Query(bool isNoTracking = true)
        {
            // u: User entity delegate, ur: UserRole entity delegate
            return base.Query(isNoTracking) // will return Users DbSet
                .Include(a => a.Books); // will include the relational Group data
                

        }

        public Task<IQueryable<AuthorQueryResponse>> Handle(AuthorQueryRequest request, CancellationToken cancellationToken)
        {

            var entityQuery = Query().Select(a => new AuthorQueryResponse
            {
                Id = a.Id,

                Name = a.FirstName + " " +a.LastName,
                books = a.Books.Select(b => b.Name).ToList()
            });

            return Task.FromResult(entityQuery);
        }
    }
}
