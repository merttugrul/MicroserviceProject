using CORE.APP.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookAPP.Domain
{
    public class Genre: Entity
    {
        [Required, StringLength(175)]
        public string Name { get; set; }

        public List<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    }
}
