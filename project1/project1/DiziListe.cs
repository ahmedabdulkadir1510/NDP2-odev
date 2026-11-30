using System;
using System.Collections;

namespace Proje1;

public class DiziListe
{
    private object[] veri;
    public int ElemanSayisi
    {
        get;
        private set;
    }

    public DiziListe(int kapasite = 4)
    {
        if (kapasite < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kapasite));
        }
        veri = new object[kapasite];
    }

    private void IndeksiDogrula(int indeks)
    {
        if (indeks < 0 || indeks >= ElemanSayisi)
        {
            throw new ArgumentOutOfRangeException(nameof(indeks));
        }
    }

    public object this[int indeks]
    {
        get
        {
            if ((uint)indeks > ElemanSayisi)
                throw new IndexOutOfRangeException();
            IndeksiDogrula(indeks);
            return veri[indeks];
        }
        set
        {
            IndeksiDogrula(indeks);
            veri[indeks] = value;
        }
    }

    public void SonaEkle(object deger)
    {
        ArayaEkle(ElemanSayisi
            , deger);
    }

    public void ArayaEkle(int indeks
        , object deger)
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
            var yeni = new object[kapasite];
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

    public int Bul(object deger)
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

    public bool VarMi(object deger)
    {
        return Bul(deger) >= 0;
    }

    public bool Sil(object deger)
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
            object gecici = veri[i];
            veri[i] = veri[j];
            veri[j] = gecici;
        }
    }

    public void Sirala()
    {
        for (int son = ElemanSayisi - 1; son > 0; son--)
        {
            bool degisti = false;
            for (int i = 0; i < son; i++)
            {
                if (Comparer.Default.Compare(veri[i]
                    , veri[i + 1]) <= 0)
                {
                    continue;
                }
                object gecici = veri[i];
                veri[i] = veri[i + 1];
                veri[i + 1] = gecici;
                degisti = true;
            }
            if (!degisti)
            {
                break;
            }
        }
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++)
        {
            yield return veri[i];
        }
    }
}
