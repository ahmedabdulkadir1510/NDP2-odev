using System;
using Proje1;

namespace project1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DiziListe sayilar = new DiziListe();

            sayilar.SonaEkle(30);
            sayilar.SonaEkle(10);
            sayilar.SonaEkle(20);

            sayilar.Sirala();

            foreach (object sayi in sayilar)
            {
                Console.WriteLine(sayi);
            }
        }
    }
}