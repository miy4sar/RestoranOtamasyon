using System;

public class Program
{
    static void Main()
    {
        Restoran r = new Restoran();

        Console.WriteLine("Merhaba, hoşgeldiniz!");

        while (true)
        {
            Console.Write("\nKaç müşteri var? (Hesap için 0 yaz): ");
            string girdi = Console.ReadLine();

            try
            {
                int kisiSayisi = int.Parse(girdi);

                if (kisiSayisi == 0)
                {
                    HesapAl(r);
                    break;
                }

                Masa masa = r.UygunMasaBul();

                if (masa == null)
                {
                    Console.WriteLine("Tüm masalar dolu, müşteri alamıyoruz.");
                    continue;
                }

                Console.WriteLine($"\nMüşteriler Masa {masa.MasaNo}'ya yerleştirildi.");

                for (int i = 1; i <= kisiSayisi; i++)
                {
                    Musteri musteri = new Musteri();
                    Console.WriteLine($"\n{i}. müşterinin siparişleri alınıyor...");

                    bool devam = true;

                    while (devam)
                    {
                        r.MenuGoster();
                        Console.Write("Seçiminiz: ");

                        try
                        {
                            int secim = int.Parse(Console.ReadLine()) - 1;

                            if (secim >= 0 && secim < r.Menu.Count)
                            {
                                musteri.SiparisEkle(r.Menu[secim]);
                                Console.Write("Başka arzunuz var mı? (e/h): ");
                                string cevap = Console.ReadLine().ToLower();

                                if (cevap == "h")
                                    devam = false;
                            }
                            else
                            {
                                Console.WriteLine("Geçersiz menü seçimi.");
                            }
                        }
                        catch
                        {
                            Console.WriteLine("Lütfen sayı giriniz!");
                        }
                    }

                    masa.MusteriEkle(musteri);
                }
            }
            catch
            {
                Console.WriteLine("Lütfen geçerli sayı giriniz!");
            }
        }

        Console.WriteLine("\nProgram sonlandı.");
    }

    static void HesapAl(Restoran r)
    {
        Console.WriteLine("\n--- HESAP ÖZETİ ---");

        foreach (var masa in r.Masalar)
        {
            if (masa.DoluMu())
            {
                Console.WriteLine($"\nMasa {masa.MasaNo}: {masa.Hesap()} TL");
            }
        }
    }
}
