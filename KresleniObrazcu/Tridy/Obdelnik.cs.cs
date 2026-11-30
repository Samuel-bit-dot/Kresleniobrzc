using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace KresleniObrazcu.Tridy
{
    public class Obdelnik : Obrazec
    {
        public Obdelnik(double x, double y, double tloustkaCary, Brush vypln, int sirka, int vyska) : base(x, y, tloustkaCary, vypln, sirka, vyska)
        {

        }
        public override void Vykresli(Canvas platno)
        {
            Rectangle obdelnik = new Rectangle();

            obdelnik.Width = Sirka;
            obdelnik.Height = Vyska;

            obdelnik.Stroke = Brushes.Black;
            obdelnik.StrokeThickness = TloustkaCary;
            obdelnik.Fill = Vypln;

            Canvas.SetLeft(obdelnik, X);
            Canvas.SetTop(obdelnik, Y);

            platno.Children.Add(obdelnik);
        }
    }
}
