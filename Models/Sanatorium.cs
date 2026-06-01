namespace WczasyApp.Models;

public class Sanatorium
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public int LiczbaMiejsc { get; set; }
    public decimal Koszt { get; set; }
    public List<Zabieg> Zabiegi { get; set; } = [];
}
