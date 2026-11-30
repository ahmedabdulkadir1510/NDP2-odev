using Proje3;

namespace project3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Yigin yigin = new Yigin();

            yigin.Doldur(1);
            yigin.Doldur(2);

            Console.WriteLine(yigin.ElemanSayisi); // 2
            Console.WriteLine(yigin.Bak());        // 2

            object[] dizi = yigin.Diziye();

            Console.WriteLine(dizi[0]); // 2
            Console.WriteLine(dizi[1]); // 1

            // foreach, GetEnumerator() metodunu kullanır.
            foreach (object deger in yigin)
            {
                Console.WriteLine(deger); // Önce 2, sonra 1
            }

            object cikan = yigin.Cek();

            Console.WriteLine(cikan);       // 2
            Console.WriteLine(yigin.Bak()); // 1

            yigin.Temizle();

            Console.WriteLine(yigin.ElemanSayisi); // 0
        }
    }
}
