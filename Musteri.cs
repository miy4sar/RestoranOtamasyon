using System.Collections.Generic;

public class Musteri
{
    public List<MenuItem> Siparisler { get; set; }

    public Musteri()
    {
        Siparisler = new List<MenuItem>();
    }

    public void SiparisEkle(MenuItem item)
    {
        Siparisler.Add(item);
    }

    public double ToplamTutar()
    {
        double toplam = 0;
        foreach (var siparis in Siparisler)
            toplam += siparis.Fiyat;

        return toplam;
    }
}
