using System;
using System.Collections;

namespace Proje4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HashTablo tablo = new HashTablo();

            tablo.Ekle(1
                , "Ali");

            tablo.Ekle(32
                , "Ayşe");

            Console.WriteLine(tablo.ElemanSayisi); // 2

            Console.WriteLine(tablo.HashUret(1));  // 1
            Console.WriteLine(tablo.HashUret(32)); // 32

            object[] anahtarlar = tablo.Anahtarlar;

            Console.WriteLine(anahtarlar[0]); // 1
            Console.WriteLine(anahtarlar[1]); // 32

            object[] degerler = tablo.Degerler;

            Console.WriteLine(degerler[0]); // Ali
            Console.WriteLine(degerler[1]); // Ayşe

            IEnumerator numarator = tablo.GetEnumerator();

            while (numarator.MoveNext())
            {
                DictionaryEntry kayit = (DictionaryEntry)numarator.Current;
                Console.WriteLine(kayit.Key + " -> " + kayit.Value);
            }

            tablo.Sil(1);

            object[] kalanAnahtarlar = tablo.Anahtarlar;

            Console.WriteLine(tablo.ElemanSayisi); // 1
            Console.WriteLine(kalanAnahtarlar[0]); // 32

            tablo.Temizle();

            Console.WriteLine(tablo.ElemanSayisi); // 0
        }
    }
}