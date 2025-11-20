using CORE.APP.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BookAPP.Domain
{
    public class Book : Entity
    {
        [Required, StringLength(175)]
        public string Name { get; set; }

        [Range(1, 10000)]
        public short? NumberOfPages { get; set; }

        [Required]
        public DateTime PublishDate { get; set; }

        [Required, Range(0.1, 999999.99)]
        public decimal Price { get; set; }

        [Required]
        public bool IsTopSeller { get; set; }

        // Foreign Key
        public int? AuthorId { get; set; }
        public Author Author { get; set; }

        // Many-to-Many
        public List<BookGenre> BookGenres { get; set; } = new List<BookGenre>();

    }
}
