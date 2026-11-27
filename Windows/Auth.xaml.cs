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
using Velosibedi.Model;

namespace Velosibedi.Windows
{
    /// <summary>
    /// Логика взаимодействия для Auth.xaml
    /// </summary>
    public partial class Auth : Window
    {
        private VelosipediEntities db = new VelosipediEntities();
        public Auth()
        {
            InitializeComponent();

        }

        private void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = db.Polzovatel.FirstOrDefault(
                    dannie => dannie.Login == LoginBox.Text && dannie.Parol == ParolBox.Text);

                if (user != null)
                {
                    new Katalog(user).Show();
                    Close();
                }
                else
                    MessageBox.Show("Неверный логин или пароль");
            } catch
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации");
            }
        }

        private void GhostButton_Click(object sender, RoutedEventArgs e)
        {
            new Katalog(null).Show();
            Close();
        }
    }
}
