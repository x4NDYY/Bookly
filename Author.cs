using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookly
{
    public class Author
    {
        [Key]
        public int author_id { get; set; }
        private string author_name;

        public string Author_Name
        {
            get { return author_name; }
            set { author_name = value; }
        }

        public List<Book> Books { get; set; } = new List<Book>();
    }
}
