using BookAPP.Domain;
using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookAPP.Features.Authors
{
    public class AuthorCreateRequest : Request, IRequest<CommandResponse>
    {
        [Required, StringLength(175)]

        public string FirstName { get; set; }

        [Required, StringLength(175)]
        public string LastName { get; set; }
    }


    public class AuthorCreateHandler : Service<Author>, IRequestHandler<AuthorCreateRequest, CommandResponse>
    {
        public AuthorCreateHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(AuthorCreateRequest request, CancellationToken cancellationToken)
        {
            if (await Query().AnyAsync(author => author.FirstName+""+author.LastName ==request.FirstName+""+request.LastName, cancellationToken))
                return Error("This Author already exists");

            var entity =new Author { 
                FirstName = request.FirstName,
                LastName = request.LastName 
            };

         

            Create(entity);
            return Success("Success", entity.Id);
        }
    }
}
