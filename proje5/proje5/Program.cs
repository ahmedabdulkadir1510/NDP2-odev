using System;
using System.Collections;

namespace Proje5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SiraliListe liste = new SiraliListe();

            liste.Ekle(30
                , "Ayşe");

            liste.Ekle(10
                , "Ali");

            liste.Ekle(20
                , "Zeynep");

            Console.WriteLine(liste.ElemanSayisi);

            object[] anahtarlar = liste.Anahtarlar;
            object[] degerler = liste.Degerler;

            Console.WriteLine(anahtarlar[0]); 
            Console.WriteLine(degerler[0]);  

            Console.WriteLine(liste.HashUret(20)); 

            IEnumerator numarator = liste.GetEnumerator();

            while (numarator.MoveNext())
            {
                DictionaryEntry kayit = (DictionaryEntry)numarator.Current;
                Console.WriteLine(kayit.Key + " -> " + kayit.Value);
            }

            liste.Sil((object)20);

            liste.Sil(0);

            object[] kalanAnahtarlar = liste.Anahtarlar;

            Console.WriteLine(kalanAnahtarlar[0]); 
            Console.WriteLine(liste.ElemanSayisi); 

            liste.Temizle();

            Console.WriteLine(liste.ElemanSayisi); 
        }
    }
}