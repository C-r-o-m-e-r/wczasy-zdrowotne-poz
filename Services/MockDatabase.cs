using WczasyApp.Models;

namespace WczasyApp.Services;

public sealed class MockDatabase
{
    public List<Sanatorium> Sanatoria { get; } = [];
    public List<Skierowanie> Skierowania { get; } = [];
    public List<Turnus> Turnusy { get; } = [];
    public List<AdminActivity> OstatniaAktywnosc { get; } = [];

    public MockDatabase()
    {
        SeedSanatoria();
        SeedSkierowania();
        SeedTurnusy();
        SeedAdminActivity();
    }

    private void SeedSanatoria()
    {
        Sanatoria.AddRange(
        [
            new Sanatorium
            {
                Id = 1,
                Nazwa = "Uzdrowisko Ciechocinek",
                Adres = "ul. Zdrojowa 12, 87-720 Ciechocinek",
                LiczbaMiejsc = 120,
                Koszt = 3200m,
                Zabiegi =
                [
                    new Zabieg { Id = 1, Nazwa = "Kąpiele solankowe", Opis = "Balneoterapia w solance", CzasTrwaniaMin = 20 },
                    new Zabieg { Id = 2, Nazwa = "Masaż leczniczy", Opis = "Masaż klasyczny kręgosłupa", CzasTrwaniaMin = 30 }
                ]
            },
            new Sanatorium
            {
                Id = 2,
                Nazwa = "Sanatorium Ustroń",
                Adres = "ul. Sanatoryjna 5, 43-450 Ustroń",
                LiczbaMiejsc = 85,
                Koszt = 4100m,
                Zabiegi =
                [
                    new Zabieg { Id = 3, Nazwa = "Inhalacje", Opis = "Terapia układu oddechowego", CzasTrwaniaMin = 15 },
                    new Zabieg { Id = 4, Nazwa = "Fizykoterapia", Opis = "Ćwiczenia w basenie", CzasTrwaniaMin = 45 }
                ]
            },
            new Sanatorium
            {
                Id = 3,
                Nazwa = "Uzdrowisko Nałęczów",
                Adres = "ul. Puławska 8, 24-150 Nałęczów",
                LiczbaMiejsc = 95,
                Koszt = 2800m,
                Zabiegi =
                [
                    new Zabieg { Id = 5, Nazwa = "Pijalnia wód", Opis = "Kuracja wodami mineralnymi", CzasTrwaniaMin = 10 },
                    new Zabieg { Id = 6, Nazwa = "Krioterapia", Opis = "Zabieg miejscowy zimnem", CzasTrwaniaMin = 5 }
                ]
            },
            new Sanatorium
            {
                Id = 4,
                Nazwa = "Sanatorium Rabka-Zdrój",
                Adres = "ul. Słoneczna 3, 34-700 Rabka-Zdrój",
                LiczbaMiejsc = 70,
                Koszt = 3600m,
                Zabiegi =
                [
                    new Zabieg { Id = 7, Nazwa = "Terapia alergologiczna", Opis = "Program dla dzieci i dorosłych", CzasTrwaniaMin = 25 },
                    new Zabieg { Id = 8, Nazwa = "Hydroterapia", Opis = "Kąpiele wodne", CzasTrwaniaMin = 20 }
                ]
            },
            new Sanatorium
            {
                Id = 5,
                Nazwa = "Uzdrowisko Kołobrzeg",
                Adres = "ul. Morska 18, 78-100 Kołobrzeg",
                LiczbaMiejsc = 150,
                Koszt = 3900m,
                Zabiegi =
                [
                    new Zabieg { Id = 9, Nazwa = "Kąpiele borowinowe", Opis = "Peloidoterapia", CzasTrwaniaMin = 30 },
                    new Zabieg { Id = 10, Nazwa = "Elektroterapia", Opis = "Diadynamik, TENS", CzasTrwaniaMin = 15 }
                ]
            },
            new Sanatorium
            {
                Id = 6,
                Nazwa = "Sanatorium Szczawnica",
                Adres = "ul. Parkowa 2, 34-460 Szczawnica",
                LiczbaMiejsc = 60,
                Koszt = 3400m,
                Zabiegi =
                [
                    new Zabieg { Id = 11, Nazwa = "Kąpiele szczawskie", Opis = "Wody szczawne", CzasTrwaniaMin = 20 },
                    new Zabieg { Id = 12, Nazwa = "Rehabilitacja ruchowa", Opis = "Zajęcia grupowe", CzasTrwaniaMin = 50 }
                ]
            }
        ]);
    }

    private void SeedSkierowania()
    {
        Skierowania.AddRange(
        [
            new Skierowanie
            {
                Id = 1,
                SanatoriumId = 3,
                SanatoriumNazwa = "Uzdrowisko Nałęczów",
                DataZlozenia = new DateTime(2022, 6, 15),
                TurnusZaawansowany = false,
                TurnusDietetyczny = true,
                TypDiety = "Niskokaloryczna",
                Status = "Zrealizowane"
            },
            new Skierowanie
            {
                Id = 2,
                SanatoriumId = 1,
                SanatoriumNazwa = "Uzdrowisko Ciechocinek",
                DataZlozenia = new DateTime(2021, 9, 5),
                TurnusZaawansowany = true,
                TurnusDietetyczny = false,
                Status = "Zrealizowane"
            }
        ]);
    }

    private void SeedTurnusy()
    {
        Turnusy.AddRange(
        [
            new Turnus { Id = 1, Nazwa = "Turnus podstawowy", Typ = "Standardowy", DataRozpoczecia = new DateOnly(2026, 6, 1), DataZakonczenia = new DateOnly(2026, 6, 21), SanatoriumId = 1 },
            new Turnus { Id = 2, Nazwa = "Turnus zaawansowany", Typ = "Zaawansowany", DataRozpoczecia = new DateOnly(2026, 7, 5), DataZakonczenia = new DateOnly(2026, 7, 26), SanatoriumId = 2 },
            new Turnus { Id = 3, Nazwa = "Turnus dietetyczny", Typ = "Dietetyczny", DataRozpoczecia = new DateOnly(2026, 8, 12), DataZakonczenia = new DateOnly(2026, 9, 2), SanatoriumId = 3 }
        ]);
    }

    private void SeedAdminActivity()
    {
        OstatniaAktywnosc.AddRange(
        [
            new AdminActivity("2026-05-30 09:14", "Nowe skierowanie", "Jan Kowalski → Uzdrowisko Kołobrzeg", "Oczekujące"),
            new AdminActivity("2026-05-29 16:42", "Akceptacja turnusu", "Anna Nowak → Sanatorium Ustroń", "Zaakceptowane"),
            new AdminActivity("2026-05-29 11:05", "Aktualizacja miejsc", "Uzdrowisko Nałęczów: +5 wolnych", "System"),
            new AdminActivity("2026-05-28 14:30", "Nowe skierowanie", "Piotr Wiśniewski → Sanatorium Rabka", "Oczekujące"),
            new AdminActivity("2026-05-27 08:55", "Anulowanie rezerwacji", "Maria Lewandowska → Ciechocinek", "Anulowane")
        ]);
    }
}

public record AdminActivity(string Data, string Zdarzenie, string Szczegoly, string Status);
