using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookly
{
    [Table("Collections_has_books")]
    public class CollectionHasBook
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Book")]
        public int Books_book_id { get; set; }
        public Book Book { get; set; }

        [ForeignKey("Collection")]
        public int Collections_collection_id { get; set; }
        public Collection Collection { get; set; }

    }
}
