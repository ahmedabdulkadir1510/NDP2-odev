using System;
using System.Collections;

namespace Proje3
{
    public class Yigin
    {
        private object[] elemanlar = new object[4];

        public int ElemanSayisi
        {
            get;
            private set;
        }

        public void Doldur(object deger)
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
                throw new InvalidOperationException("Yığın boş.");
            }

            return elemanlar[ElemanSayisi - 1];
        }

        public object Cek()
        {
            object cikan = Bak();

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
                int kaynakIndeks = ElemanSayisi - 1 - i;
                sonuc[i] = elemanlar[kaynakIndeks];
            }

            return sonuc;
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = ElemanSayisi - 1; i >= 0; i--)
            {
                yield return elemanlar[i];
            }
        }
    }
}