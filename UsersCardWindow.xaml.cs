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
    /// Логика взаимодействия для UsersCardWindow.xaml
    /// </summary>
    public partial class UsersCardWindow : Window
    {
        private User currentUser;
        public UsersCardWindow(User user)
        {
            InitializeComponent();

            currentUser = user;
            UsernameCard.Text = user.reader_Name;
            EmailCard.Text = user.reader_Email;
        }
    }
}
