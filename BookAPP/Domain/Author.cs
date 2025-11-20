using CORE.APP.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookAPP.Domain
{
    public class Author: Entity
    {
        [Required, StringLength(175)]
        public string FirstName { get; set; }
        [Required, StringLength(175)]
        public string LastName { get; set; }

        public List<Book> Books { get; set; }=new List<Book>();
    }
}
