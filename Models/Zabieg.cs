namespace WczasyApp.Models;

public class Zabieg
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
    public int CzasTrwaniaMin { get; set; }
}
