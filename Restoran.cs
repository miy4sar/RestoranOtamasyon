using System;
using System.Collections.Generic;

public class Restoran
{
    public List<Masa> Masalar { get; set; }
    public List<MenuItem> Menu { get; set; }

    public Restoran()
    {
        Masalar = new List<Masa>();
        for (int i = 1; i <= 5; i++)
            Masalar.Add(new Masa(i));

        Menu = new List<MenuItem>();
        VarsayilanMenuYukle();
    }

    private void VarsayilanMenuYukle()
    {
        Menu.Add(new MenuItem { Ad = "Mercimek Çorbası", Fiyat = 40, Kategori = MenuItemType.Corba });
        Menu.Add(new MenuItem { Ad = "Yayla Çorbası", Fiyat = 45, Kategori = MenuItemType.Corba });
        Menu.Add(new MenuItem { Ad = "Ezogelin", Fiyat = 54.5, Kategori = MenuItemType.Corba });

        Menu.Add(new MenuItem { Ad = "Kuru Fasulye", Fiyat = 90, Kategori = MenuItemType.Yemek });
        Menu.Add(new MenuItem { Ad = "Pilav Üstü Tavuk", Fiyat = 85, Kategori = MenuItemType.Yemek });

        Menu.Add(new MenuItem { Ad = "Kola", Fiyat = 30, Kategori = MenuItemType.Icecek });
        Menu.Add(new MenuItem { Ad = "Ayran", Fiyat = 20, Kategori = MenuItemType.Icecek });

        Menu.Add(new MenuItem { Ad = "Sütlaç", Fiyat = 45, Kategori = MenuItemType.Tatli });
        Menu.Add(new MenuItem { Ad = "Kazandibi", Fiyat = 50, Kategori = MenuItemType.Tatli });
    }

    public void MenuGoster()
    {
        Console.WriteLine("\n--- MENÜ ---");

        for (int i = 0; i < Menu.Count; i++)
            Console.WriteLine($"{i + 1}) {Menu[i]}");
    }

    public Masa UygunMasaBul()
    {
        foreach (var masa in Masalar)
            if (!masa.DoluMu())
                return masa;

        return null;
    }
}
