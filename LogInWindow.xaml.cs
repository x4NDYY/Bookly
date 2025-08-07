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
using System.IO;

namespace Bookly
{
    /// <summary>
    /// Логика взаимодействия для LogInWindow.xaml
    /// </summary>
    public partial class LogInWindow : Window
    {
        public LogInWindow()
        {
            InitializeComponent();
        }

        private void Continue_Click(object sender, RoutedEventArgs e)
        {

            string reader_name = textBoxUsername.Text.Trim();
            string reader_password = textBoxPassword.Text.Trim();

            if (reader_name.Length < 5)
            {
                textBoxUsername.ToolTip = "Username must be more than 5 characters!";
                textBoxUsername.Background = Brushes.OrangeRed;

            }
            else if (reader_password.Length < 5)
            {
                textBoxPassword.ToolTip = "Password must be more than 5 characters!";
                textBoxPassword.Background = Brushes.OrangeRed;
            }
            else
            {
                textBoxUsername.ToolTip = "";
                textBoxUsername.Background = Brushes.White;
                textBoxPassword.ToolTip = "";
                textBoxPassword.Background = Brushes.White;

                User authUser = null;
                using (ApplicationContext context = new ApplicationContext())
                {
                    authUser = context.Users.Where(reader => reader.reader_Name == reader_name &&
                    reader.reader_Password == reader_password).FirstOrDefault();
                }

                if (authUser != null)
                {
                    StartWindow startWindow = new StartWindow(authUser);
                    startWindow.Show();
                    Close();   
                }
                else
                    MessageBox.Show("Ошибка!");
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
