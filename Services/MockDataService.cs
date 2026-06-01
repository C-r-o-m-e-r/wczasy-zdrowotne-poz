using WczasyApp.Models;

namespace WczasyApp.Services;

public class MockDataService
{
    private readonly MockDatabase _db;
    private int _nextSkierowanieId;

    public static readonly string[] TypyDiety =
    [
        "Bezglutenowa",
        "Niskokaloryczna",
        "Dla cukrzyków",
        "Wegetariańska",
        "Niskosodowa"
    ];

    public MockDataService(MockDatabase db)
    {
        _db = db;
        _nextSkierowanieId = db.Skierowania.Count > 0
            ? db.Skierowania.Max(s => s.Id) + 1
            : 1;
    }

    public IReadOnlyList<Sanatorium> GetSanatoria() => _db.Sanatoria;

    public Sanatorium? GetSanatorium(int id) =>
        _db.Sanatoria.FirstOrDefault(s => s.Id == id);

    public IReadOnlyList<Skierowanie> GetSkierowania() =>
        _db.Skierowania.OrderByDescending(s => s.DataZlozenia).ToList();

    public bool CanSubmitSkierowanie()
    {
        var limitDate = DateTime.Today.AddYears(-3);
        return !_db.Skierowania.Any(s =>
            s.DataZlozenia >= limitDate &&
            s.Status is not "Anulowane" and not "Odrzucone");
    }

    public string GetRuleStatusMessage() =>
        CanSubmitSkierowanie()
            ? "Status reguły: Możesz złożyć skierowanie (Limit 1 na 3 lata)"
            : "Status reguły: Osiągnięto limit — możesz złożyć kolejne skierowanie dopiero po upływie 3 lat od ostatniego";

    public Skierowanie AddSkierowanie(
        int sanatoriumId,
        bool turnusZaawansowany,
        bool turnusDietetyczny,
        string? typDiety)
    {
        var sanatorium = GetSanatorium(sanatoriumId)
            ?? throw new InvalidOperationException("Nie znaleziono sanatorium.");

        var skierowanie = new Skierowanie
        {
            Id = _nextSkierowanieId++,
            SanatoriumId = sanatoriumId,
            SanatoriumNazwa = sanatorium.Nazwa,
            DataZlozenia = DateTime.Now,
            TurnusZaawansowany = turnusZaawansowany,
            TurnusDietetyczny = turnusDietetyczny,
            TypDiety = turnusDietetyczny ? typDiety : null,
            Status = "Oczekujące"
        };

        _db.Skierowania.Add(skierowanie);
        _db.OstatniaAktywnosc.Insert(0, new AdminActivity(
            DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            "Nowe skierowanie",
            $"Pacjent → {sanatorium.Nazwa}",
            "Oczekujące"));

        return skierowanie;
    }

    public AdminStats GetAdminStats() => new(
        AktywniPacjenci: 142,
        SredniKoszt: _db.Sanatoria.Count > 0
            ? Math.Round(_db.Sanatoria.Average(s => s.Koszt), 0)
            : 0,
        WolneMiejsca: _db.Sanatoria.Sum(s => s.LiczbaMiejsc) - 38,
        OczekujaceSkierowania: _db.Skierowania.Count(s => s.Status == "Oczekujące")
    );

    public IReadOnlyList<AdminActivity> GetRecentActivity() => _db.OstatniaAktywnosc;
}

public record AdminStats(int AktywniPacjenci, decimal SredniKoszt, int WolneMiejsca, int OczekujaceSkierowania);
