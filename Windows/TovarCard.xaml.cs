using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Velosibedi.Model;

namespace Velosibedi.Windows
{
    public partial class TovarCard : UserControl
    {
        private VelosipediEntities db = new VelosipediEntities();
        public TovarCard(Tovar tovar)
        {
            InitializeComponent();
            try
            {
                ImaBox.Text = tovar.ImaKategoria + " | " + tovar.Ima;
                OpisanieBox.Text = "Описание: " + tovar.Opisanie;
                ProizvoditelBox.Text = "Производитель: " + tovar.ImaProizvoditel;
                PostavshikBox.Text = "Поставщик: " + tovar.ImaPostavshik;
                CenaBox.Text = "Цена: " + tovar.Cena.ToString();
                EdinicaBox.Text = "Измерение: " + tovar.Edinica;
                KolichestvoBox.Text = "Количество: " + tovar.Kolichestvo.ToString();
                SkidkaBox.Text = "Скидка: " + tovar.Skidka.ToString();

                if (string.IsNullOrEmpty(tovar.Photo))
                    PhotoBox.Source = new BitmapImage(new Uri("/Resources/picture.png", UriKind.Relative));
                else
                    PhotoBox.Source = new BitmapImage(new Uri("/Resources/" + tovar.Photo, UriKind.Relative));

                if (tovar.Skidka > 15)
                    Background = (Brush)new BrushConverter().ConvertFromString("#483D8B");

                if (tovar.Skidka > 0)
                    CenaBox.Foreground = Brushes.Red;
                    CenaBox.TextDecorations = TextDecorations.Strikethrough;
                    ItogCenaBox.Text = (tovar.Cena - tovar.Cena * tovar.Skidka / 100).ToString();
                    ItogCenaBox.Foreground = Brushes.Black;

                if (tovar.Kolichestvo <= 0)
                    Background = (Brush)new BrushConverter().ConvertFromString("Gray");

            } catch
            {
                MessageBox.Show("Ошибка загрузки товара");
            }
        }
    }
}
