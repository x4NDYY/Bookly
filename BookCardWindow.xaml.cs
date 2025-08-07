using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Bookly
{
    /// <summary>
    /// Логика взаимодействия для BookCardWindow.xaml
    /// </summary>
    public partial class BookCardWindow : Window
    {
        private Book currentBook;
        private User currentUser;
        public BookCardWindow(Book book, User user)
        {
            InitializeComponent();

            currentBook = book;
            currentUser = user;
            BookNameCard.Text = book.book_name;
            AuthorNameCard.Text = book.Author.Author_Name;
        }

        private void AddToCollection_Click(object sender, RoutedEventArgs e)
        {
            SelectCollectionWindow selectCollectionWindow = new SelectCollectionWindow(currentUser);

            if (selectCollectionWindow.ShowDialog() == true)
            {
                var selectedCollection = selectCollectionWindow.SelectedCollection;

                if (selectedCollection != null)
                {
                    using (var context = new ApplicationContext())
                    {
                        var link = new CollectionHasBook
                        {
                            Books_book_id = currentBook.book_id,
                            Collections_collection_id = selectedCollection.collection_id
                        };

                        context.CollectionHasBooks.Add(link);
                        context.SaveChanges();

                        MessageBox.Show("Книга добавлена в коллекцию.");
                    }
                }
            }
        }

        private void Like_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new ApplicationContext())
            {
                // Проверяем, есть ли уже такая запись
                var existingLike = context.Ratings.FirstOrDefault(r =>
                    r.Books_book_id == currentBook.book_id &&
                    r.Users_reader_id == currentUser.reader_id);

                if (existingLike != null)
                {
                    // Книга уже в избранном — удаляем
                    context.Ratings.Remove(existingLike);
                    context.SaveChanges();

                    MessageBox.Show("Книга удалена из избранного.");
                }
                else
                {
                    // Книги ещё нет в избранном — добавляем
                    var newLike = new Rating
                    {
                        Books_book_id = currentBook.book_id,
                        Users_reader_id = currentUser.reader_id
                    };

                    context.Ratings.Add(newLike);
                    context.SaveChanges();

                    MessageBox.Show("Книга добавлена в избранное.");
                }
            }
        }


    }
}
