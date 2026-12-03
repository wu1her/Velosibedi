using System.Linq;
using System.Windows;
using Velosibedi.Model;

namespace Velosibedi.Windows
{
    public partial class Katalog : Window
    {
        private VelosipediEntities db = new VelosipediEntities();
        bool pravoredactir;
        public Katalog(Polzovatel polzovatel)
        {
            InitializeComponent();

            if (polzovatel != null)
            {
                if (polzovatel.Role.Any(rol => rol.ID_Role == 1 || rol.ID_Role == 2))
                {
                    PoiskAndFiltr.Visibility = Visibility.Visible;
                }
                if (polzovatel.Role.Any(rol => rol.ID_Role == 1))
                {
                    pravoredactir = true;
                    TovarAddButton.Visibility = Visibility.Visible;
                }

                ImaUserBox.Text = polzovatel.Ima;
            }
            else
                ImaUserBox.Text = "Гость";

            var proizvpditeli = db.Proizvoditel
                .Select(proizvoditel => proizvoditel.Ima)
                .ToList();

            proizvpditeli.Insert(0, "Все производители");
            FiltrProizvoditel.ItemsSource = proizvpditeli;
            FiltrProizvoditel.SelectedIndex = 0;

            Obnova();
        }
        public void Obnova()
        {
            db.Dispose();
            db = new VelosipediEntities();

            var vsetovary = db.Tovar.ToList();
            var tovary = vsetovary.AsEnumerable();

            var poisk = PoiskBox.Text.Trim().ToLower();
            var vybor = FiltrProizvoditel.SelectedItem.ToString();

            tovary = tovary.Where(tovar => tovar.Ima.ToLower().Contains(poisk));

            if (FiltrProizvoditel.SelectedIndex > 0)
            {
                tovary = tovary.Where(
                    tovar => tovar.Proizvoditel.Any(Proizvoditel => Proizvoditel.Ima == vybor));
            }
            if (Sortirovka.SelectedIndex == 1)
                tovary = tovary.OrderBy(tovar => tovar.Cena);
            if (Sortirovka.SelectedIndex == 2)
                tovary = tovary.OrderByDescending(tovar => tovar.Cena);
            if (Sortirovka.SelectedIndex == 3)
                tovary = tovary.OrderBy(tovar => tovar.Kolichestvo);
            if (Sortirovka.SelectedIndex == 4)
                tovary = tovary.OrderByDescending(tovar => tovar.Kolichestvo);
            if (Sortirovka.SelectedIndex == 5)
                tovary = tovary.OrderBy(tovar => tovar.Skidka);
            if (Sortirovka.SelectedIndex == 6)
                tovary = tovary.OrderByDescending(tovar => tovar.Skidka);

            Cards.Children.Clear();
            foreach (var tovar in tovary)
            {
                var card = new TovarCard(tovar);
                if (pravoredactir == true)
                {
                    card.MouseDoubleClick += (s, e) =>
                    {
                        if (new TovarRedactor(tovar).ShowDialog() == true)
                            Obnova();
                    };
                }
                Cards.Children.Add(card);
            }
        }
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            new Auth().Show();
            Close();
        }

        private void ObnovaVizov(object sender, RoutedEventArgs e)
        {
            Obnova();
        }

        private void TovarAddButton_Click(object sender, RoutedEventArgs e)
        {
            if (new TovarRedactor(null).ShowDialog() == true)
                Obnova();
        }
    }
}
