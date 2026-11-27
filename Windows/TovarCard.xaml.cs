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
    /// Логика взаимодействия для TovarCard.xaml
    /// </summary>
    public partial class TovarCard : UserControl
    {
        private VelosipediEntities db = new VelosipediEntities();
        public TovarCard(Tovar tovar)
        {
            InitializeComponent();

            ImaBox.Text = tovar.ImaKategoria + " | " + tovar.Ima;
            OpisanieBox.Text = "Описание: " + tovar.Opisanie;
            ProizvoditelBox.Text = "Производитель: " + tovar.ImaProizvoditel;
            PostavshikBox.Text = "Поставщик: " + tovar.ImaPostavshik;
            CenaBox.Text = "Цена: " + tovar.Cena.ToString();
            EdinicaBox.Text = "Измерение: " + tovar.Edinica;
            KolichestvoBox.Text = "Описание: " + tovar.Kolichestvo.ToString();
            SkidkaBox.Text = "Скидка: " + tovar.Skidka.ToString();

            try
            {
                PhotoBox.Source = new BitmapImage(new Uri("/Resources/" + tovar.Photo, UriKind.Relative));

                if(string.IsNullOrEmpty(tovar.Photo))
                    PhotoBox.Source = new BitmapImage(new Uri("/Resources/picture.png", UriKind.Relative));
            }
            catch
            {
                PhotoBox.Source = new BitmapImage(new Uri("/Resources/picture.png", UriKind.Relative));
            }
            
            if (tovar.Skidka > 15)
            {
                Background = (Brush)new BrushConverter().ConvertFromString("#483D8B");
            }
            if (tovar.Skidka > 0)
            {
                CenaBox.Foreground = Brushes.Red;
                CenaBox.TextDecorations = TextDecorations.Strikethrough;

                ItogCenaBox.Text = (tovar.Cena - tovar.Cena * tovar.Skidka / 100).ToString();
                ItogCenaBox.Foreground = Brushes.Black;
            }
        }
    }
}
