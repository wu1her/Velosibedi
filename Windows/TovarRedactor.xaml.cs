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
    public partial class TovarRedactor : Window
    {
        private VelosipediEntities db = new VelosipediEntities();
        public TovarRedactor(Tovar tovar)
        {
            InitializeComponent();
            if (tovar != null)
            {
                Title = "Редактирование товара";
                ImaBox.Text = tovar.Ima;
                OpisanieBox.Text = tovar.Opisanie;
                ProizvoditelBox.ItemsSource = 
                CenaBox.Text = tovar.Cena.ToString();
                EdinicaBox.Text = tovar.Edinica;
                KolichestvoBox.Text =tovar.Kolichestvo.ToString();
                SkidkaBox.Text = tovar.Skidka.ToString();

                try
                {
                    PhotoBox.Source = new BitmapImage(new Uri("/Resources/" + tovar.Photo, UriKind.Relative));

                    if (string.IsNullOrEmpty(tovar.Photo))
                        PhotoBox.Source = new BitmapImage(new Uri("/Resources/picture.png", UriKind.Relative));
                }
                catch
                {
                    PhotoBox.Source = new BitmapImage(new Uri("/Resources/picture.png", UriKind.Relative));
                }
            }
        }

        private void Photo_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
