using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace KresleniObrazcu.Tridy
{
    public class Trojuhelnik : Obrazec
    {
        public Trojuhelnik(double x, double y, double tloustkaCary, Brush vypln, int sirka, int vyska) : base(x, y, tloustkaCary, vypln, sirka, vyska)
        {
            TloustkaCary = tloustkaCary;
        }
        public override void Vykresli(Canvas platno)
        {
            Polygon trojuhelnik = new Polygon
            {
                Points = new PointCollection()
                {
                    new Point(Sirka/2, 0),
                    new Point(0, Vyska),
                    new Point(Sirka, Vyska)
                },

                Stroke = Brushes.Black,
                StrokeThickness = TloustkaCary,
                Fill = Vypln
            };

            Canvas.SetLeft(trojuhelnik, X);
            Canvas.SetTop(trojuhelnik, Y);

            platno.Children.Add(trojuhelnik);
        }
    }
}
