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

namespace BookAPP.Features.Books
{


    public class BookUpdateRequest:Request ,IRequest<CommandResponse>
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

        public List<int> GenreIds { get; set; }
    }
    public class BookUpdateHandler : Service<Book>, IRequestHandler<BookUpdateRequest, CommandResponse>
    {
        public BookUpdateHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Book> Query(bool isNoTracking = true)
        {
            return base.Query(isNoTracking).Include(b => b.BookGenres).ThenInclude(bg => bg.Genre); 
        }

        public async Task<CommandResponse> Handle(BookUpdateRequest request, CancellationToken cancellationToken)
        {
            // Book varlığını ve mevcut BookGenres'ı izleyerek getir.
            var entity = await Query(false) 
                .Include(b => b.BookGenres)
                .SingleOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

            if (entity == null)
                return Error("Book not found");
            
            entity.Name = request.Name.Trim();
            entity.AuthorId = request.AuthorId;
            entity.Price = request.Price;
            entity.PublishDate = request.PublishDate;
            entity.NumberOfPages = request.NumberOfPages;
            entity.IsTopSeller = request.IsTopSeller;

            // Mevcut BookGenre ilişkilerini sil (ÖNEMLİ: Bu, EF'nin izlediği entity üzerindeki listedir!)
            entity.BookGenres.Clear();

            // Yeni ilişkileri ekle
            if (request.GenreIds != null)
            {
                foreach (var gid in request.GenreIds.Distinct()) 
                {
                    entity.BookGenres.Add(new BookGenre
                    {
                        GenreId = gid,
                        // BookId = entity.Id, // Zaten Book nesnesinin altındayız, gerek yok
                    });
                }
            }

            //  Kaydet
            Update(entity);

            return Success("Book updated successfully.", entity.Id);
        }



    }

}
