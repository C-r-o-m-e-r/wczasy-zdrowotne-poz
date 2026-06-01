namespace WczasyApp.Models;

public class Skierowanie
{
    public int Id { get; set; }
    public int SanatoriumId { get; set; }
    public string SanatoriumNazwa { get; set; } = string.Empty;
    public DateTime DataZlozenia { get; set; }
    public bool TurnusZaawansowany { get; set; }
    public bool TurnusDietetyczny { get; set; }
    public string? TypDiety { get; set; }
    public string Status { get; set; } = "Oczekujące";
}
