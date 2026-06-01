# Wczasy Zdrowotne POZ - System Rezerwacji 🏥

## Opis projektu / Project Description
Aplikacja webowa typu SPA (Single Page Application) stworzona w technologii **C# Blazor**, realizująca proces rezerwacji turnusów w sanatoriach. 
Projekt został zaprojektowany z naciskiem na czystą architekturę, walidację złożonych reguł biznesowych oraz responsywny interfejs użytkownika, eliminując potrzebę tworzenia statycznych makiet.

## Technologie / Tech Stack
* **Framework:** .NET (C# Blazor)
* **UI / Styling:** HTML5, CSS3, Bootstrap 5
* **Architektura:** Single Page Application (SPA)

## Kluczowe funkcjonalności / Key Features
* 🔄 **Dynamiczna rezerwacja:** Interfejs płynnie dostosowuje się do wyborów użytkownika (np. opcje dietetyczne rozwijają się warunkowo w zależności od wybranego turnusu).
* 🛡️ **Walidacja reguł biznesowych (Business Logic):** Automatyczna weryfikacja historii pacjenta (np. system blokuje możliwość wysłania wniosku, jeśli od poprzedniego skierowania nie minęły 3 lata).
* 📊 **Panel Administratora:** Dedykowany widok dla pracowników urzędu i lekarzy, prezentujący kluczowe statystyki (KPI) oraz zarządzanie wnioskami.

## Jak uruchomić / How to run
1. Sklonuj repozytorium:
   `git clone https://github.com/C-r-o-m-e-r/wczasy-zdrowotne-poz`
2. Otwórz projekt w środowisku Visual Studio, Rider lub Visual Studio Code.
3. W terminalu uruchom komendę:
   `dotnet run`