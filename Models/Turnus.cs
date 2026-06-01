namespace WczasyApp.Models;

public class Turnus
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public string Typ { get; set; } = string.Empty;
    public DateOnly DataRozpoczecia { get; set; }
    public DateOnly DataZakonczenia { get; set; }
    public int SanatoriumId { get; set; }
}
