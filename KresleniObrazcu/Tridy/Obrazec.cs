using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using System.Windows.Media;

namespace KresleniObrazcu.Tridy
{
    public abstract class Obrazec
    {
        public double X { get; set; }
        public double Y { get; set; }

        public double TloustkaCary { get; set; }
        public Brush Vypln { get; set; }

        public int Sirka {  get; set; }
        public int Vyska { get; set; }

        public Obrazec(double x, double y, double tloustkaCary, Brush vypln, int sirka, int vyska) 
        { 
            X = x;
            Y = y;
            TloustkaCary = tloustkaCary;
            Vypln = vypln;
            Sirka = sirka;
            Vyska = vyska;
        }

        public abstract void Vykresli(Canvas platno);
    }
}
