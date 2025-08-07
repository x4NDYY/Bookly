using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace Bookly
{
    internal class ApplicationContext : DbContext
    {

        public DbSet<User> Users { get; set; }
        public DbSet<Collection> Collections { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<CollectionHasBook> CollectionHasBooks { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public ApplicationContext() : base("DefaultConnection") { }
    }
}
