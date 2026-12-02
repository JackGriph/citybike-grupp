# CityBike

Backend och tester för CityBike, ett påhittat företag som hyr ut elcyklar. Projektet görs i kursen Test, verifiering och certifiering.

## Krav

- .NET 10 SDK (kontrollera med `dotnet --version`)
- Git

## Kom igång

```bash
git clone <repo-url>
cd <repo-mapp>
dotnet test tests/CityBike.Tests
```

Alla tester ska vara gröna. Tester som är markerade med `Skip` hör till kända fynd i `docs/fynd.md`.

## Struktur

- `src/CityBike.Core`: domänklasser, till exempel `PriceCalculator`, `BookingService` och `TripService`
- `tests/CityBike.Tests`: enhetstester med xUnit och Moq
- `docs/`: testplan, teamregler och fynd

## Arbetssätt

Se `docs/teamregler.md`. Allt arbete sker på egna grenar och slås ihop via granskade pull requests.
