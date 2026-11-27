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
    /// Логика взаимодействия для Katalog.xaml
    /// </summary>
    public partial class Katalog : Window
    {
        private VelosipediEntities db = new VelosipediEntities();
        public Katalog(Polzovatel polzovatel)
        {
            InitializeComponent();

            if (polzovatel != null)
                ImaUserBox.Text = polzovatel.Ima;
            else
                ImaUserBox.Text = "Гость";

            var tovary = db.Tovar.ToList();
            foreach (var tovar in tovary)
                Cards.Children.Add(new TovarCard(tovar));
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            new Auth().Show();
            Close();
        }
    }
}
