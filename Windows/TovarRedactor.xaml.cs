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
using Microsoft.Win32;

namespace Velosibedi.Windows
{
    public partial class TovarRedactor : Window
    {
        private VelosipediEntities db = new VelosipediEntities();
        private Tovar tovar;
        public TovarRedactor(Tovar tovarperedan)
        {
            InitializeComponent();

            try
            {
                ProizvoditelBox.ItemsSource = db.Proizvoditel.ToList();
                KategoriaBox.ItemsSource = db.Kategoria.ToList();
                PostavshikBox.ItemsSource = db.Postavshik.ToList();

                if (tovarperedan != null)
                {
                    tovar = db.Tovar.Find(tovarperedan.Artikul);

                    Title = "Редактирование товара";
                    ImaBox.Text = tovar.Ima;
                    OpisanieBox.Text = tovar.Opisanie;
                    ProizvoditelBox.SelectedItem = tovar.Proizvoditel.FirstOrDefault();
                    KategoriaBox.SelectedItem = tovar.Kategoria.FirstOrDefault();
                    PostavshikBox.SelectedItem = tovar.Postavshik.FirstOrDefault();
                    CenaBox.Text = tovar.Cena.ToString();
                    EdinicaBox.Text = tovar.Edinica;
                    KolichestvoBox.Text = tovar.Kolichestvo.ToString();
                    SkidkaBox.Text = tovar.Skidka.ToString();

                    if (string.IsNullOrEmpty(tovar.Photo))
                        PhotoBox.Source = new BitmapImage(new Uri("/Resources/picture.png", UriKind.Relative));
                    else
                        PhotoBox.Source = new BitmapImage(new Uri("/Resources/" + tovar.Photo, UriKind.Relative));
                }
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки данных");
            }
        }

        private void Photo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new OpenFileDialog() { Filter = "Фото|*.jpg;*.png;*.jpeg" };
                if (dialog.ShowDialog() != true) return;
                var photo = new BitmapImage(new Uri(dialog.FileName));
                if (photo.PixelHeight > 200 || photo.PixelWidth > 300)
                {
                    MessageBox.Show("Фото не должно быть больше 200 на 300 пикселей");
                    return;
                }

                PhotoBox.Source = photo;
                tovar.Photo = photo.ToString();
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки фото");
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if(
                    string.IsNullOrEmpty(ImaBox.Text) ||
                    string.IsNullOrEmpty(EdinicaBox.Text) ||
                    string.IsNullOrEmpty(OpisanieBox.Text) ||
                    string.IsNullOrEmpty(CenaBox.Text) ||
                    string.IsNullOrEmpty(KolichestvoBox.Text) ||
                    string.IsNullOrEmpty(SkidkaBox.Text) ||
                    KategoriaBox.SelectedItem == null ||
                    PostavshikBox.SelectedItem == null ||
                    ProizvoditelBox.SelectedItem == null)
                    {
                    MessageBox.Show("Поля не должны быть пустыми");
                    }
                    
                if (tovar == null)
                {
                    tovar = new Tovar { Artikul = Guid.NewGuid().ToString("N").Substring(0, 10) };
                    db.Tovar.Add(tovar);
                }

                tovar.Ima = ImaBox.Text;
                tovar.Opisanie = OpisanieBox.Text;
                tovar.Edinica = EdinicaBox.Text;
                tovar.Cena = decimal.Parse(CenaBox.Text);
                tovar.Kolichestvo = int.Parse(KolichestvoBox.Text);
                tovar.Skidka = int.Parse(SkidkaBox.Text);

                tovar.Kategoria.Clear();
                tovar.Postavshik.Clear();
                tovar.Proizvoditel.Clear();
                
                tovar.Kategoria.Add((Kategoria)KategoriaBox.SelectedItem);
                tovar.Postavshik.Add((Postavshik)PostavshikBox.SelectedItem);
                tovar.Proizvoditel.Add((Proizvoditel)ProizvoditelBox.SelectedItem);

                db.SaveChanges();
                DialogResult = true;
            }
            catch
            {
                MessageBox.Show("Введите правильные данные","Ошибка сохранения");
            }
        }
    }
}
