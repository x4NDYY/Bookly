using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookly
{
    public class Book
    {
        [Key]
        public int book_id { get; set; }

        public int number_of_readings { get; set; }

        public string book_name { get; set; }

        // Внешний ключ к пользователю
        [ForeignKey("Author")]
        public int Authors_author_id { get; set; }

        // Навигационное свойство для связи с Book
        public Author Author { get; set; }

        /*
        public Book() { }

        public Book(string book_Name, int author_Id)
        {
            book_name = book_Name;
            author_id = author_Id;
            number_of_reading = 0;
        }*/
    }
}
