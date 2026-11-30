using System;
using System.Collections;

namespace Proje2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kuyruk kuyruk = new Kuyruk();

            // 1. KuyrugaGir: Önce 1, sonra 2 kuyruğun sonuna eklenir.
            kuyruk.KuyrugaGir(1);
            kuyruk.KuyrugaGir(2);

            // 2. ElemanSayisi: Kuyrukta kaç eleman olduğunu gösterir.
            Console.WriteLine(kuyruk.ElemanSayisi); // 2

            // 3. Bak: İlk elemanı kuyruktan çıkarmadan gösterir.
            Console.WriteLine(kuyruk.Bak()); // 1

            // 4. Diziye: Elemanları kuyruk sırasıyla bir diziye kopyalar.
            object[] dizi = kuyruk.Diziye();

            Console.WriteLine(dizi[0]); // 1
            Console.WriteLine(dizi[1]); // 2

            // 5. GetEnumerator: Elemanları baştan sona tek tek gezer.
            IEnumerator numarator = kuyruk.GetEnumerator();

            while (numarator.MoveNext())
            {
                Console.WriteLine(numarator.Current); // Önce 1, sonra 2
            }

            // 6. KuyruktanCik: İlk elemanı çıkarır ve geri döndürür.
            object cikan = kuyruk.KuyruktanCik();

            Console.WriteLine(cikan);        // 1
            Console.WriteLine(kuyruk.Bak()); // 2

            // 7. Temizle: Kuyrukta kalan bütün elemanları siler.
            kuyruk.Temizle();

            Console.WriteLine(kuyruk.ElemanSayisi); // 0
        }
    }
}