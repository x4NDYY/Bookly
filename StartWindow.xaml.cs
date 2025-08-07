using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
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
    /// Логика взаимодействия для StartWindow.xaml
    /// </summary>
    public partial class StartWindow : Window
    {
        private User currentUser;

        public StartWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
            Loaded += StartWindow_LoadedAsync; // событие при полной загрузке окна
        }

        private async void StartWindow_LoadedAsync(object sender, RoutedEventArgs e)
        {
            var importer = new BookImporter();
            await importer.ImportBooksAsync(); // асинхронный импорт
            DisplayBooks(); // затем загрузка на экран
        }

        private void DisplayBooks()
        {
            using (var context = new ApplicationContext())
            {
                var booksWithAuthors = context.Books.Include("Author").ToList();

                foreach (var book in booksWithAuthors)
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

                    // Контейнер внутри карточки
                    StackPanel panel = new StackPanel();

                    // Автор
                    TextBlock authorText = new TextBlock
                    {
                        Text = $"Author:\n{book.Author.Author_Name}",
                        FontWeight = FontWeights.Regular,
                        FontSize = 24,
                        Margin = new Thickness(20)
                    };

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
                        FontSize= 24,
                        Margin = new Thickness(20)
                    };

                    openBookCard.Click += OpenBookCard_Click; // привязываем обработчик
                    openBookCard.Tag = book.book_id; // сохраняем ID книги (или сам объект book)

                    /*Image bookCover = new Image
                    {
                        Source = 
                    };*/

                    panel.Children.Add(authorText);
                    panel.Children.Add(bookText);
                    panel.Children.Add(openBookCard);

                    bookCard.Child = panel;

                    BooksPanel.Children.Add(bookCard);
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

        private void UserCard_Click(object sender, RoutedEventArgs e)
        {
            UsersCardWindow usersCardWindow = new UsersCardWindow(currentUser);
            usersCardWindow.Show();
        }

        private void ReaderBooks_Click(object sender, RoutedEventArgs e)
        {
            ReaderBooksWindow readerBooksWindow = new ReaderBooksWindow(currentUser);
            readerBooksWindow.Show();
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

        
    }
}
