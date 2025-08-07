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
    /// Логика взаимодействия для SingUpWindow.xaml
    /// </summary>
    public partial class SingUpWindow : Window
    {
        ApplicationContext db;

        public SingUpWindow()
        {
            InitializeComponent();

            db = new ApplicationContext();
        }

        private void Continue_Click(object sender, RoutedEventArgs e)
        {
            string reader_name = textBoxUsername.Text.Trim();
            string reader_email = textBoxEmail.Text.Trim();
            string reader_password = textBoxPassword.Text.Trim();

            if (reader_name.Length < 5)
            {
                textBoxUsername.ToolTip = "Username must be more than 5 characters!";
                textBoxUsername.Background = Brushes.OrangeRed;

            }
            else if (reader_email.Length < 5 || !reader_email.Contains("@") || !reader_email.Contains("."))
            {
                textBoxEmail.ToolTip = "Email must be more than 5 characters or entered incorrectly!";
                textBoxEmail.Background = Brushes.OrangeRed;
            }
            else if (reader_password.Length < 5)
            {
                textBoxPassword.ToolTip = "Password must be more than 5 characters!";
                textBoxEmail.Background = Brushes.OrangeRed;
            }
            else
            {
                textBoxUsername.ToolTip = "";
                textBoxUsername.Background = Brushes.White;
                textBoxEmail.ToolTip = "";
                textBoxEmail.Background = Brushes.White;
                textBoxPassword.ToolTip = "";
                textBoxPassword.Background = Brushes.White;

                Console.WriteLine("All right!");
                User user = new User(reader_name, reader_email, reader_password);

                db.Users.Add(user);
                db.SaveChanges();

                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                Close();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}
