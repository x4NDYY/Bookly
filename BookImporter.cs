using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Bookly
{
    public class BookImporter
    {
        private readonly string booksRootPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Books");

        public async Task ImportBooksAsync()
        {
            string booksRootPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Books");

            if (!Directory.Exists(booksRootPath))
            {
                MessageBox.Show($"Папка Books не найдена: {booksRootPath}");
                return;
            }

            try
            {
                var authorFolders = Directory.GetDirectories(booksRootPath);

                await Task.Run(() =>
                {
                    Parallel.ForEach(authorFolders, authorFolder =>
                    {
                        using (var context = new ApplicationContext())
                        {
                            string authorName = Path.GetFileName(authorFolder);

                            // Находим или создаем автора
                            var author = context.Authors.FirstOrDefault(a => a.Author_Name == authorName);
                            if (author == null)
                            {
                                author = new Author { Author_Name = authorName };
                                context.Authors.Add(author);
                                context.SaveChanges(); 
                            }

                            var bookFiles = Directory.GetFiles(authorFolder, "*.txt");

                            foreach (var bookFile in bookFiles)
                            {
                                string bookName = Path.GetFileNameWithoutExtension(bookFile);

                                bool bookExists = context.Books.Any(b => b.book_name == bookName && b.Authors_author_id == author.author_id);
                                if (!bookExists)
                                {
                                    var book = new Book
                                    {
                                        book_name = bookName,
                                        Authors_author_id = author.author_id,
                                        number_of_readings = 0
                                    };

                                    context.Books.Add(book);
                                }
                            }

                            context.SaveChanges();
                        }
                    });
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при параллельном импорте: " + ex.ToString());
            }
        }


    }
}
