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
    /// Логика взаимодействия для ReaderBooksWindow.xaml
    /// </summary>
    public partial class ReaderBooksWindow : Window
    {
        private User currentUser;
        public ReaderBooksWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
            DisplayBooks();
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

        private void Collection_Click(object sender, RoutedEventArgs e)
        {
            ReaderCollectionWindow readerCollectionWindow = new ReaderCollectionWindow(currentUser);
            readerCollectionWindow.Show();
            Close();
        }

        private void Main_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }

        private void DisplayBooks()
        {
            using (var context = new ApplicationContext())
            {
                // Получаем список избранных книг для текущего пользователя, включая авторов
                var favoriteBooks = context.Ratings
                    .Where(r => r.Users_reader_id == currentUser.reader_id)
                    .Include(r => r.Book.Author) // загружаем связанные книги и авторов
                    .Select(r => r.Book)
                    .ToList();

                RatingBooks.Children.Clear(); // очищаем панель перед обновлением

                foreach (var book in favoriteBooks)
                {
                    // Создаём прямоугольную карточку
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
                        Margin = new Thickness(20),
                        Tag = book.book_id
                    };

                    openBookCard.Click += OpenBookCard_Click;

                    panel.Children.Add(bookText);
                    panel.Children.Add(openBookCard);

                    bookCard.Child = panel;

                    RatingBooks.Children.Add(bookCard);
                }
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
