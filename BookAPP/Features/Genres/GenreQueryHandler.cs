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
    public class GenreQueryRequest : Request, IRequest<IQueryable<GenreQueryResponse>>
    {

    }

    public class GenreQueryResponse : Response
    {
        public string Name { get; set; }
        //public List<string> BookGenres { get; set; }
        public string Guid { get; set; } = System.Guid.NewGuid().ToString();

    }
    public class GenreQueryHandler : Service<Genre>, IRequestHandler<GenreQueryRequest, IQueryable<GenreQueryResponse>>
    {
        public GenreQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Genre> Query(bool isNoTracking = true)
        {
            // u: User entity delegate, ur: UserRole entity delegate
            return base.Query(isNoTracking); // will return Users 

        }

        public Task<IQueryable<GenreQueryResponse>> Handle(GenreQueryRequest request, CancellationToken cancellationToken)
        {
            var entityQuery = Query().Select(b => new GenreQueryResponse
            {
                Id = b.Id,

                Name = b.Name
            });

            return Task.FromResult(entityQuery);
        }

    }
}
