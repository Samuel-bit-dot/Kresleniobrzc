using KresleniObrazcu.Tridy;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KresleniObrazcu
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Obrazec> obrazce = new List<Obrazec>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Platno_MouseLeftButtonDown(
            object sender, MouseButtonEventArgs e)
        {
            // Zjištění souřadnic kliknutí
            Point pozice = e.GetPosition(platno);

            double x = pozice.X;
            double y = pozice.Y;



            int width = int.Parse(WidthText.Text);
            int height = int.Parse(HeightText.Text);

            // Výběr typu obrazce
            int typ = cmbObrazec.SelectedIndex;

            Obrazec obrazec;

            

            // Nastavení tloušťky čáry
            ComboBoxItem polozkaTloustka =
                (ComboBoxItem)cmbTloustka.SelectedItem;

            

            double tloustka = double.Parse(polozkaTloustka.Content.ToString()!);

            // Nastavení barvy výplně
            int barva = cmbVypln.SelectedIndex;
            Brush vypln;

            switch (barva)
            {
                case 0:
                    vypln = Brushes.LightBlue;
                    break;

                case 1:
                    vypln = Brushes.LightGreen;
                    break;

                case 2:
                    vypln = Brushes.Yellow;
                    break;

                case 3:
                    vypln = Brushes.LightCoral;
                    break;

                default:
                    vypln = Brushes.Transparent;
                    break;
            }

            switch (typ)
            {
                case 0:
                    obrazec = new Obdelnik(x, y, tloustka, vypln, width, height);
                    break;

                case 1:
                    obrazec = new Elipsa(x, y, tloustka, vypln, width, height);
                    break;

                case 2:
                    obrazec = new Trojuhelnik(x, y, tloustka, vypln, width, height);
                    break;

                case 3:
                    obrazec = new Kruh(x, y, tloustka, vypln, width, height);
                    break;

                default:
                    return;
            }


            

            // Vykreslení obrazce
            obrazec.Vykresli(platno);

            // Uložení objektu do kolekce
            obrazce.Add(obrazec);

            // Výpis do seznamu
            lstObrazce.Items.Add(
                $"{obrazec.GetType().Name} " +
                $"X: {x:F0}, Y: {y:F0}, " +
                $"čára: {obrazec.TloustkaCary}");
        }

        private void BtnSmazat_Click(
            object sender, RoutedEventArgs e)
        {
            platno.Children.Clear();
            obrazce.Clear();
            lstObrazce.Items.Clear();
        }

        private void cmbObrazec_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(WidthTxt != null)
            {
                int typ = cmbObrazec.SelectedIndex;

                if (typ == 3)
                {
                    WidthTxt.Content = "Poloměr:";
                    Height.Visibility = Visibility.Collapsed;
                }
                else
                {
                    WidthTxt.Content = "Šířka:";
                    Height.Visibility = Visibility.Visible;
                }
            }
            
        }
    }
}