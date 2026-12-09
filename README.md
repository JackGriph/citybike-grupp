# CityBike

Backend och tester för CityBike, ett påhittat företag som hyr ut elcyklar. Projektet görs i kursen Test, verifiering och certifiering.

## Krav

- .NET 10 SDK (kontrollera med `dotnet --version`)
- Git

## Kom igång

```bash
git clone https://github.com/JackGriph/citybike-grupp.git
cd citybike-grupp
```

## Kör testerna

Det finns två testprojekt som körs var för sig:

```bash
dotnet test tests/CityBike.Tests
dotnet test tests/CityBike.Api.Tests
```

Kör kommandona med sökväg. `dotnet test` utan sökväg fungerar inte i rotmappen eftersom repot saknar en solution-fil.

- `tests/CityBike.Tests`: enhetstester och komponentintegrationstester med xUnit och Moq
- `tests/CityBike.Api.Tests`: integrationstester mot API:et med WebApplicationFactory

Alla tester ska vara gröna. Fynden som testerna hittade finns i [docs/fynd.md](docs/fynd.md) och är rättade. Nya buggar markeras med `Skip` i testet och skrivs in i docs/fynd.md.

## Starta API:et

```bash
dotnet run --project src/CityBike.Api
```

API:et startar på `http://localhost:5177`. Webbläsaren som öppnas visar 404 på startsidan, vilket är normalt. Stoppa API:et med Ctrl + C.

Kontrollera att API:et fungerar genom att öppna `http://localhost:5177/api/price?seconds=61` i webbläsaren. Svaret ska vara `{"seconds":61,"price":15.00}`, alltså 15 kr.

Admin-endpointen `/api/admin/customers` kräver headern `X-Api-Key`. Utan den svarar API:et 401 Unauthorized, vilket är avsiktligt.

## Struktur

- `src/CityBike.Core`: domänklasser, till exempel `PriceCalculator`, `BookingService` och `TripService`
- `src/CityBike.Api`: Web API med endpoints för pris, cyklar och admin
- `tests/CityBike.Tests`: enhetstester och komponentintegrationstester
- `tests/CityBike.Api.Tests`: integrationstester mot API:et
- `docs/`: [testplan](docs/testplan.md), [teamregler](docs/teamregler.md), [fynd](docs/fynd.md) och [kodanalys](docs/kodanalys.md)

## Arbetssätt

Se [docs/teamregler.md](docs/teamregler.md). Allt arbete sker på egna grenar och slås ihop via granskade pull requests. Roller och ansvar finns i [testplanen](docs/testplan.md).