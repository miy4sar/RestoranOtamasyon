using System.Collections.Generic;

public class Masa
{
    public int MasaNo { get; set; }
    public List<Musteri> Musteriler { get; set; }

    public Masa(int no)
    {
        MasaNo = no;
        Musteriler = new List<Musteri>();
    }

    public bool DoluMu()
    {
        return Musteriler.Count > 0;
    }

    public void MusteriEkle(Musteri m)
    {
        Musteriler.Add(m);
    }

    public double Hesap()
    {
        double toplam = 0;

        foreach (var m in Musteriler)
            toplam += m.ToplamTutar();

        return toplam;
    }
}
