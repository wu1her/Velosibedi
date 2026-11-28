using System.Linq;
using System.Windows;
using Velosibedi.Model;

namespace Velosibedi.Windows
{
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
