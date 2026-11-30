using System;
using System.Collections;
using System.Collections.Generic;

namespace Proje6;

public class Liste<T> 
{
    private T[] veri;
    public int ElemanSayisi
    {
        get;
        private set;
    }

    public Liste(int kapasite = 4)
    {
        if (kapasite < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kapasite));
        }
        veri = new T[kapasite];
    }

    private void IndeksiDogrula(int indeks)
    {
        if (indeks < 0 || indeks >= ElemanSayisi)
        {
            throw new ArgumentOutOfRangeException(nameof(indeks));
        }
    }

    public T this[int indeks]
    {
        get
        {
            IndeksiDogrula(indeks);
            return veri[indeks];
        }
        set
        {
            IndeksiDogrula(indeks);
            veri[indeks] = value;
        }
    }

    public void Ekle(T deger)
    {
        Ekle(ElemanSayisi
            , deger);
    }

    public void Ekle(int indeks
        , T deger)
    {
        if (indeks < 0 || indeks > ElemanSayisi)
        {
            throw new ArgumentOutOfRangeException(nameof(indeks));
        }
        if (ElemanSayisi == veri.Length)
        {
            int kapasite = 4;
            if (veri.Length > 0)
            {
                kapasite = checked(veri.Length * 2);
            }
            var yeni = new T[kapasite];
            for (int i = 0; i < ElemanSayisi; i++)
            {
                yeni[i] = veri[i];
            }
            veri = yeni;
        }
        for (int i = ElemanSayisi; i > indeks; i--)
        {
            veri[i] = veri[i - 1];
        }
        veri[indeks] = deger;
        ElemanSayisi++;
    }

    public int Bul(T deger)
    {
        for (int i = 0; i < ElemanSayisi; i++)
        {
            if (object.Equals(veri[i]
                , deger))
            {
                return i;
            }
        }
        return -1;
    }

    public bool VarMi(T deger)
    {
        return Bul(deger) >= 0;
    }

    public bool Sil(T deger)
    {
        int indeks = Bul(deger);
        if (indeks < 0)
        {
            return false;
        }
        Sil(indeks);
        return true;
    }

    public void Sil(int indeks)
    {
        IndeksiDogrula(indeks);
        for (int i = indeks + 1; i < ElemanSayisi; i++)
        {
            veri[i - 1] = veri[i];
        }
        ElemanSayisi--;
        veri[ElemanSayisi] = default;
    }

    public void Temizle()
    {
        while (ElemanSayisi > 0)
        {
            ElemanSayisi--;
            veri[ElemanSayisi] = default;
        }
    }

    public void TerCevir()
    {
        for (int i = 0; i < ElemanSayisi / 2; i++)
        {
            int j = ElemanSayisi - 1 - i;
            T gecici = veri[i];
            veri[i] = veri[j];
            veri[j] = gecici;
        }
    }

    public void Sirala()
    {
        for (int i = 1; i < ElemanSayisi; i++)
        {
            T secilen = veri[i];
            int j = i;
            while (j > 0 && Comparer<T>.Default.Compare(veri[j - 1]
                , secilen) > 0)
            {
                veri[j] = veri[j - 1];
                j--;
            }
            veri[j] = secilen;
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++)
        {
            yield return veri[i];
        }
    }

   
}
