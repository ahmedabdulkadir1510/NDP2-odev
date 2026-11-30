using System;
using System.Collections;

namespace Proje5;

public class SiraliListe
{
    private DictionaryEntry[] kayitlar = new DictionaryEntry[4];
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

    private object[] AlanlariKopyala(bool anahtar)
    {
        var sonuc = new object[ElemanSayisi];
        int i = 0;
        foreach (DictionaryEntry kayit in this)
        {
            if (anahtar)
            {
                sonuc[i] = kayit.Key;
            }
            else
            {
                sonuc[i] = kayit.Value;
            }
            i++;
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

    private int EklemeYeri(object anahtar)
    {
        if (anahtar == null)
        {
            throw new ArgumentNullException(nameof(anahtar));
        }
        int sol = 0;
        int sag = ElemanSayisi;
        while (sol < sag)
        {
            int orta = sol + (sag - sol) / 2;
            if (Comparer.Default.Compare(kayitlar[orta].Key
                , anahtar) < 0)
            {
                sol = orta + 1;
            }
            else
            {
                sag = orta;
            }
        }
        return sol;
    }

    private bool AyniAnahtar(int indeks
        , object anahtar)
    {
        return indeks < ElemanSayisi && Comparer.Default.Compare(kayitlar[indeks].Key
            , anahtar) == 0;
    }

    public void Ekle(object anahtar
        , object deger)
    {
        int indeks = EklemeYeri(anahtar);
        if (AyniAnahtar(indeks
            , anahtar))
        {
            throw new ArgumentException("Anahtar zaten var."
                , nameof(anahtar));
        }
        if (ElemanSayisi == kayitlar.Length)
        {
            var yeni = new DictionaryEntry[checked(kayitlar.Length * 2)];
            for (int i = 0; i < ElemanSayisi; i++)
            {
                yeni[i] = kayitlar[i];
            }
            kayitlar = yeni;
        }
        for (int i = ElemanSayisi; i > indeks; i--)
        {
            kayitlar[i] = kayitlar[i - 1];
        }
        kayitlar[indeks] = new DictionaryEntry(anahtar
            , deger);
        ElemanSayisi++;
    }

    public void Sil(object anahtar)
    {
        int indeks = EklemeYeri(anahtar);
        if (AyniAnahtar(indeks
            , anahtar))
        {
            Sil(indeks);
        }
    }

    public void Sil(int indeks)
    {
        if (indeks < 0 || indeks >= ElemanSayisi)
        {
            throw new ArgumentOutOfRangeException(nameof(indeks));
        }
        for (int i = indeks + 1; i < ElemanSayisi; i++)
        {
            kayitlar[i - 1] = kayitlar[i];
        }
        ElemanSayisi--;
        kayitlar[ElemanSayisi] = default;
    }

    public void Temizle()
    {
        while (ElemanSayisi > 0)
        {
            ElemanSayisi--;
            kayitlar[ElemanSayisi] = default;
        }
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++)
        {
            yield return kayitlar[i];
        }
    }
}
