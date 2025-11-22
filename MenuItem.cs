public class MenuItem
{
    public string Ad { get; set; }
    public MenuItemType Kategori { get; set; }
    public double Fiyat { get; set; }

    public override string ToString()
    {
        return $"{Ad} - {Fiyat} TL ({Kategori})";
    }
}
