using System;
using System.Collections;

namespace Proje2
{
    public class Kuyruk
    {
        private object[] elemanlar = new object[4];

        public int ElemanSayisi
        {
            get;
            private set;
        }

        public void KuyrugaGir(object deger)
        {
            if (ElemanSayisi == elemanlar.Length)
            {
                int yeniKapasite = elemanlar.Length * 2;
                object[] yeniDizi = new object[yeniKapasite];

                for (int i = 0; i < ElemanSayisi; i++)
                {
                    yeniDizi[i] = elemanlar[i];
                }

                elemanlar = yeniDizi;
            }

            elemanlar[ElemanSayisi] = deger;
            ElemanSayisi++;
        }

        public object Bak()
        {
            if (ElemanSayisi == 0)
            {
                throw new InvalidOperationException("Kuyruk boş.");
            }

            return elemanlar[0];
        }

        public object KuyruktanCik()
        {
            object cikan = Bak();

            for (int i = 1; i < ElemanSayisi; i++)
            {
                elemanlar[i - 1] = elemanlar[i];
            }

            ElemanSayisi--;
            elemanlar[ElemanSayisi] = null;

            return cikan;
        }

        public void Temizle()
        {
            for (int i = 0; i < ElemanSayisi; i++)
            {
                elemanlar[i] = null;
            }

            ElemanSayisi = 0;
        }

        public object[] Diziye()
        {
            object[] sonuc = new object[ElemanSayisi];

            for (int i = 0; i < ElemanSayisi; i++)
            {
                sonuc[i] = elemanlar[i];
            }

            return sonuc;
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < ElemanSayisi; i++)
            {
                yield return elemanlar[i];
            }
        }
    }
}