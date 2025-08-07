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
    /// Логика взаимодействия для UsersCollectionWindow.xaml
    /// </summary>
    public partial class UsersCollectionWindow : Window
    {
        private User currentUser;

        public UsersCollectionWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string collectionName = CollectionName.Text.Trim();

            if (string.IsNullOrWhiteSpace(collectionName))
            {
                MessageBox.Show("Введите название коллекции.");
                return;
            }

            using (var db = new ApplicationContext())
            {
                var newCollection = new Collection
                {
                    Collection_Name = collectionName,
                    Users_reader_id = currentUser.reader_id
                };

                db.Collections.Add(newCollection);
                db.SaveChanges();
            }

            MessageBox.Show("Коллекция создана.");

            // Очистка поля ввода
            CollectionName.Text = "";
            Close();
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            ReaderCollectionWindow readerCollectionWindow = new ReaderCollectionWindow(currentUser);
            readerCollectionWindow.Show();
            CollectionName.Text = "";
            Close();
        }
    }
}
