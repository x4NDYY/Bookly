using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookly
{
    public class Rating
    {
        [Key]
        public int rating_id { get; set; }

        [ForeignKey("Book")]
        public int Books_book_id { get; set; }
        public Book Book { get; set; }

        [ForeignKey("User")]
        public int Users_reader_id { get; set; }
        public User User { get; set; }
    }
}
