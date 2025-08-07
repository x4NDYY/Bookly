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
    /// Логика взаимодействия для ReaderCollectionWindow.xaml
    /// </summary>
    public partial class ReaderCollectionWindow : Window
    {
        private User currentUser;
        private CollectionHasBook collectionHasBook;
        public ReaderCollectionWindow(User user)
        {
            InitializeComponent();
            DisplayCollections(user);
            currentUser = user;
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

        private void AddCollection_Click(object sender, RoutedEventArgs e)
        {
            UsersCollectionWindow usersCollectionWindow = new UsersCollectionWindow(currentUser);
            usersCollectionWindow.Show();
        }

        private void DisplayCollections(User user)
        {
            using (var context = new ApplicationContext())
            {
                currentUser = user;
                int currentUserId = currentUser.reader_id;

                // Получаем коллекции только текущего пользователя
                var userCollections = context.Collections
                    .Include("User")
                    .Where(c => c.Users_reader_id == currentUserId)
                    .ToList();

                foreach (var collection in userCollections)
                {
                    // Карточка коллекции
                    Border collectionCard = new Border
                    {
                        Width = 400,
                        Height = 300,
                        BorderThickness = new Thickness(5),
                        BorderBrush = Brushes.DarkSlateBlue,
                        Background = Brushes.LightSteelBlue,
                        CornerRadius = new CornerRadius(35),
                        Margin = new Thickness(25)
                    };

                    StackPanel panel = new StackPanel();
                    Grid grid = new Grid();

                    // Название коллекции
                    TextBlock nameText = new TextBlock
                    {
                        Text = $"Collection:\n{collection.Collection_Name}",  // предполагаемое имя свойства
                        FontWeight = FontWeights.Bold,
                        FontSize = 24,
                        Margin = new Thickness(20)
                    };

                    // Имя пользователя
                    TextBlock userText = new TextBlock
                    {
                        Text = $"Created by:\n{collection.User.reader_Name}",  // предполагаемое имя свойства
                        FontWeight = FontWeights.Regular,
                        FontSize = 20,
                        Margin = new Thickness(20)
                    };

                    Button openCollection = new Button
                    {
                        Content = "Open",
                        Background = Brushes.White,
                        Width = 100,
                        Height = 50,
                        FontSize = 20,
                        Margin = new Thickness(20),
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    Button deleteCollection = new Button
                    {
                        Content = "Delete",
                        Background = Brushes.White,
                        Width = 100,
                        Height = 50,
                        FontSize = 20,
                        Margin = new Thickness(20),
                        HorizontalAlignment = HorizontalAlignment.Right
                    };

                    openCollection.Click += openCollection_Click; // привязываем обработчик
                    openCollection.Tag = collection.collection_id; // сохраняем ID книги (или сам объект book)
                    deleteCollection.Click += deleteCollection_Click; // привязываем обработчик
                    deleteCollection.Tag = collection.collection_id; // сохраняем ID книги (или сам объект book)


                    grid.Children.Add(openCollection);
                    grid.Children.Add(deleteCollection);
                    panel.Children.Add(nameText);
                    panel.Children.Add(userText);
                    panel.Children.Add(grid);
                    

                    collectionCard.Child = panel;

                    CollectionsPanel.Children.Add(collectionCard);
                }
            }
        }

        private void openCollection_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int collectionId)
            {
                using (var context = new ApplicationContext())
                {
                    var collection = context.Collections.FirstOrDefault(c => c.collection_id == collectionId);

                    if (collection != null)
                    {
                        // Пример: открыть новое окно или показать MessageBox
                        CollectionWindow collectionWindow = new CollectionWindow(currentUser, collection);
                        collectionWindow.Show();
                        Close();
                    }
                }
            }
        }

        private void deleteCollection_Click(Object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int collectionId)
            {
                try
                {
                    // Запрос подтверждения перед удалением
                    var result = MessageBox.Show("Are you sure you want to delete this collection?",
                                              "Confirm deletion",
                                              MessageBoxButton.YesNo,
                                              MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        using (var context = new ApplicationContext())
                        {
                            // Находим коллекцию для удаления
                            var collectionToDelete = context.Collections
                                .FirstOrDefault(c => c.collection_id == collectionId);

                            if (collectionToDelete != null)
                            {
                                // Удаляем коллекцию
                                context.Collections.Remove(collectionToDelete);
                                context.SaveChanges();

                                // Обновляем UI или выводим сообщение
                                MessageBox.Show("Collection successfully deleted!");

                                // Здесь можно обновить список коллекций, если нужно
                                // RefreshCollectionsList();
                            }
                            else
                            {
                                MessageBox.Show("Collection not found!");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting collection: {ex.Message}");
                    // Для отладки:
                    // MessageBox.Show(ex.ToString());
                }
            }
        }

    }
}
