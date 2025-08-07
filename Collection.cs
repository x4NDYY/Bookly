using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookly
{
    public class Collection
    {
        [Key]
        public int collection_id { get; set; }

        private string collection_name;

        public string Collection_Name
        {
            get { return collection_name; }
            set { collection_name = value; }
        }

        // Внешний ключ к пользователю
        [ForeignKey("User")]
        public int Users_reader_id { get; set; }

        // Навигационное свойство для связи с User
        public User User { get; set; }

        public Collection() { }

        public Collection(string collection_name, int reader_id)
        {
            this.collection_name = collection_name;
            Users_reader_id = reader_id;
        }
    }
}
