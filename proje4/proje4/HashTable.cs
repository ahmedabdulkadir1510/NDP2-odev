using System;
using System.Collections;

namespace Proje4
{
    public class HashTablo
    {
        private readonly DictionaryEntry[][] kovalar = new DictionaryEntry[31][];
        private readonly int[] kovaElemanSayilari = new int[31];

        public int ElemanSayisi
        {
            get;
            private set;
        }

        public object[] Anahtarlar
        {
            get
            {
                return AlanlariKopyala(true);
            }
        }

        public object[] Degerler
        {
            get
            {
                return AlanlariKopyala(false);
            }
        }

        private object[] AlanlariKopyala(bool anahtarlariAl)
        {
            object[] sonuc = new object[ElemanSayisi];
            int indeks = 0;

            foreach (DictionaryEntry kayit in this)
            {
                if (anahtarlariAl)
                {
                    sonuc[indeks] = kayit.Key;
                }
                else
                {
                    sonuc[indeks] = kayit.Value;
                }

                indeks++;
            }

            return sonuc;
        }

        public int HashUret(object anahtar)
        {
            if (anahtar == null)
            {
                throw new ArgumentNullException(nameof(anahtar));
            }

            return anahtar.GetHashCode() & int.MaxValue;
        }

        private int AnahtarIndeksiniBul(int kovaIndeksi
            , object anahtar)
        {
            DictionaryEntry[] kova = kovalar[kovaIndeksi];
            int adet = kovaElemanSayilari[kovaIndeksi];

            for (int i = 0; i < adet; i++)
            {
                if (object.Equals(kova[i].Key
                    , anahtar))
                {
                    return i;
                }
            }

            return -1;
        }

        public void Ekle(object anahtar
            , object deger)
        {
            int kovaIndeksi = HashUret(anahtar) % kovalar.Length;
            int kayitIndeksi = AnahtarIndeksiniBul(kovaIndeksi
                , anahtar);

            if (kayitIndeksi >= 0)
            {
                throw new ArgumentException("Anahtar zaten var."
                    , nameof(anahtar));
            }

            int adet = kovaElemanSayilari[kovaIndeksi];
            DictionaryEntry[] kova = kovalar[kovaIndeksi];

            if (kova == null)
            {
                kova = new DictionaryEntry[4];
                kovalar[kovaIndeksi] = kova;
            }
            else if (adet == kova.Length)
            {
                int yeniKapasite = checked(kova.Length * 2);
                DictionaryEntry[] yeniKova = new DictionaryEntry[yeniKapasite];

                for (int i = 0; i < adet; i++)
                {
                    yeniKova[i] = kova[i];
                }

                kova = yeniKova;
                kovalar[kovaIndeksi] = kova;
            }

            kova[adet] = new DictionaryEntry(anahtar
                , deger);

            kovaElemanSayilari[kovaIndeksi]++;
            ElemanSayisi++;
        }

        public void Sil(object anahtar)
        {
            int kovaIndeksi = HashUret(anahtar) % kovalar.Length;
            int kayitIndeksi = AnahtarIndeksiniBul(kovaIndeksi
                , anahtar);

            if (kayitIndeksi < 0)
            {
                return;
            }

            DictionaryEntry[] kova = kovalar[kovaIndeksi];
            int sonIndeks = kovaElemanSayilari[kovaIndeksi] - 1;

            for (int i = kayitIndeksi; i < sonIndeks; i++)
            {
                kova[i] = kova[i + 1];
            }

            kova[sonIndeks] = default;
            kovaElemanSayilari[kovaIndeksi]--;
            ElemanSayisi--;
        }

        public void Temizle()
        {
            for (int i = 0; i < kovalar.Length; i++)
            {
                kovalar[i] = null;
                kovaElemanSayilari[i] = 0;
            }

            ElemanSayisi = 0;
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < kovalar.Length; i++)
            {
                int adet = kovaElemanSayilari[i];

                for (int j = 0; j < adet; j++)
                {
                    yield return kovalar[i][j];
                }
            }
        }
    }
}