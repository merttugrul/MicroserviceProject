using CORE.APP.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookAPP.Domain
{
    public class BookGenre: Entity
    {
        // Book table connection
        [Required]
        public int BookId { get; set; }
        public Book Book { get; set; }

        //Genre table connection
        [Required]
        public int GenreId {  get; set; }
        public Genre Genre { get; set; }
    }
}
