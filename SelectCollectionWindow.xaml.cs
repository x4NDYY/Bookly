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
    /// Логика взаимодействия для SelectCollectionWindow.xaml
    /// </summary>
    public partial class SelectCollectionWindow : Window
    {
        private User currentUser;
        public Collection SelectedCollection { get; private set; }
        public SelectCollectionWindow(User user)
        {
            InitializeComponent();

            currentUser = user;

            using (var context = new ApplicationContext())
            {
                var collections = context.Collections
                    .Where(c => c.Users_reader_id == currentUser.reader_id)
                    .ToList();

                CollectionsComboBox.ItemsSource = collections;
                CollectionsComboBox.DisplayMemberPath = "Collection_Name"; // укажи правильное имя свойства
                CollectionsComboBox.SelectedIndex = 0;
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (CollectionsComboBox.SelectedItem is Collection selected)
            {
                SelectedCollection = selected;
                DialogResult = true;
                Close();
            }
            else
                MessageBox.Show("Пожалуйста, выберите коллекцию.");
        }
    }
}
