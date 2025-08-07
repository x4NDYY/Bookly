using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    /// Логика взаимодействия для CollectionWindow.xaml
    /// </summary>
    public partial class CollectionWindow : Window
    {
        private Collection currentCollection;
        private User currentUser;
        public CollectionWindow(User user, Collection collection)
        {
            InitializeComponent();

            currentCollection = collection;
            currentUser = user;
            collectionName.Text = collection.Collection_Name;
            DisplayBooks(currentCollection.collection_id);  // Загружаем книги этой коллекции
        }

        private void UserCard_Click(object sender, RoutedEventArgs e)
        {
            UsersCardWindow usersCardWindow = new UsersCardWindow(currentUser);
            usersCardWindow.Show();
        }
        private void Start_Click(object sender, RoutedEventArgs e)
        {
            StartWindow startWindow = new StartWindow(currentUser);
            startWindow.Show();
            Close();
        }

        private void ReaderBooks_Click(object sender, RoutedEventArgs e)
        {
            ReaderBooksWindow readerBooks = new ReaderBooksWindow(currentUser);
            readerBooks.Show();
            Close();
        }

        private void Main_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }

        private void Collection_Click(object sender, RoutedEventArgs e)
        {
            ReaderCollectionWindow readerCollectionWindow = new ReaderCollectionWindow(currentUser);
            readerCollectionWindow.Show();
            Close();
        }

        private void DisplayBooks(int collectionId)  // Принимаем ID коллекции
        {
            using (var context = new ApplicationContext())
            {
                // Загружаем все книги, которые есть в данной коллекции
                var booksInCollection = context.CollectionHasBooks
                    .Where(chb => chb.Collections_collection_id == collectionId)  // Фильтр по коллекции
                    .Include(chb => chb.Book)  // Загружаем связанную книгу
                    .Select(chb => chb.Book)  // Выбираем сами книги (а не связи)
                    .ToList();

                // Очищаем панель перед добавлением новых книг
                BooksPanel.Children.Clear();

                foreach (var book in booksInCollection)
                {
                    // Создаём карточку книги
                    Border bookCard = new Border
                    {
                        Width = 400,
                        Height = 550,
                        BorderThickness = new Thickness(5),
                        BorderBrush = Brushes.Black,
                        Background = Brushes.Gray,
                        CornerRadius = new CornerRadius(35),
                        Margin = new Thickness(25)
                    };

                    StackPanel panel = new StackPanel();

                    // Название книги
                    TextBlock bookText = new TextBlock
                    {
                        Text = $"Book:\n{book.book_name}",
                        Margin = new Thickness(20),
                        FontWeight = FontWeights.Regular,
                        FontSize = 24
                    };

                    Button openBookCard = new Button
                    {
                        Content = "Open book card",
                        Background = Brushes.White,
                        Width = 100,
                        Height = 50,
                        FontSize = 24,
                        Margin = new Thickness(20)
                    };

                    openBookCard.Click += OpenBookCard_Click;
                    openBookCard.Tag = book.book_id;

                    panel.Children.Add(bookText);
                    panel.Children.Add(openBookCard);

                    bookCard.Child = panel;
                    BooksPanel.Children.Add(bookCard);
                }
            }
        }

        private void OpenCollection_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int collectionId)
            {
                DisplayBooks(collectionId);  // Загружаем книги этой коллекции
            }
        }

        private void OpenBookCard_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int bookId)
            {
                using (var context = new ApplicationContext())
                {
                    var book = context.Books.Include("Author").FirstOrDefault(b => b.book_id == bookId);

                    if (book != null)
                    {
                        // Пример: открыть новое окно или показать MessageBox
                        BookCardWindow bookCardWindow = new BookCardWindow(book, currentUser); // передаём объект книги
                        bookCardWindow.Show(); // или .Show()
                    }
                }
            }
        }
    }
}
