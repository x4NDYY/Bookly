using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookly
{
     public class User
    {
        [Key]
        public int reader_id { get; set; }

        private string reader_name, reader_email, reader_password;

        public string reader_Name
        {
            get { return reader_name; }
            set { reader_name = value; }
        }

        public string reader_Email
        {
            get { return reader_email; }
            set { reader_email = value; }
        }

        public string reader_Password
        {
            get { return reader_password; }
            set { reader_password = value; }
        }

        public User() { }

        public User(string reader_name, string reader_email, string reader_password)
        {
            this.reader_name = reader_name;
            this.reader_email = reader_email;
            this.reader_password = reader_password;
        }
    }
}
