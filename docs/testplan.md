# Testplan: CityBike TripService

## Syfte och omfattning

Planen beskriver hur vi testar TripService i CityBike. Syftet är att visa att reglerna T1 till T6 och prisreglerna P1 till P3 fungerar när en resa avslutas.

Vi testar:
- TripService med reglerna T1 till T6
- priset för en resa enligt P1 till P3
- ett integrationstest

Vi testar inte:
- appen i mobilen och styrenheten i cykeln
- riktig betalning och riktig databas, de ersätts av testdubbler
- prestanda och last
- rättning av fel i TripService, fel skrivs i docs/fynd.md och rättas i lektion 7

## Risker

Sannolikhet (S) och konsekvens (K) går från 1 till 3. Värdet är S gånger K. Vi testar de högsta värdena först.

- Kunden betalar två gånger för samma resa (T4): S 2, K 3, värde 6
- En misslyckad betalning kan inte göras igen (T5): S 2, K 3, värde 6
- Fel pris vid gränsvärden, till exempel 60 och 61 sekunder (T3, P2): S 2, K 2, värde 4
- Kunden betalar för en okänd eller redan avslutad resa (T1, T2): S 1, K 3, värde 3
- Kunden betalar för en resa där sluttiden är före starttiden (T6): S 1, K 2, värde 2

## Testnivåer och verktyg

Vi använder två nivåer:
- Enhetstest: TripService testas ensam. Databasen, betalningen och klockan ersätts med Moq. Testerna är snabba och vi styr tiden själva. Basklassen TripServiceTestBase ger alla samma start.
- Integrationstest: TripService körs med riktig InMemoryTripRepository och riktig PriceCalculator. Bara betalningen och klockan är fejkade, eftersom de pratar med omvärlden. API:et testas också med WebApplicationFactory, som startar det i en testserver.

Alla tester skrivs med xUnit. Vi gör inte systemtest eller acceptanstest, eftersom appen och cykeln inte finns med.

## Spårbarhet

- T1: en okänd resa ger TripNotFound och ingen betalning. TripServiceT1T2Tests (B)
- T2: en avslutad resa ger AlreadyEnded och ingen betalning. TripServiceT1T2Tests (B)
- T3: priset vid 0, 59, 60, 61 och 1080 sekunder samt sekundbråk. TripServiceT3Tests (C)
- T4: en lyckad betalning ger Completed och görs exakt en gång. TripServiceT4T5Tests (D)
- T5: en misslyckad betalning ger PaymentFailed och resan kan avslutas igen. TripServiceT4T5Tests (D)
- T6: en sluttid före starttiden ger InvalidTrip och ingen betalning. TripServiceT6Tests (E)

Integrationstestet TripServiceIntegrationTests går igenom hela flödet och täcker T2, T4 och T5.

## Miljö och data

Testerna körs lokalt med .NET 10 SDK:

    dotnet test tests/CityBike.Tests
    dotnet test tests/CityBike.Api.Tests

Alla tester ska vara gröna innan någon ber om granskning. Ingen riktig databas, betalning eller nätverk används.

All data är påhittad. TripServiceTestBase skapar en resa med Id 1, cykel 7 och kund 42, som startar 9 december 2026 kl 10.00 UTC. Klockan är fejkad, så tiden är samma varje gång testerna körs. API:et har cyklar i minnet och två påhittade kundnamn. Vi använder inga riktiga personuppgifter.

## Roller och tidplan

- A, JackGriph: repot, TripService, testbasen, API:et och kodanalysen. Granskar B:s testplan och E:s pull request.
- B, ThanosMakedas: testplanen och tester för T1 och T2. Granskar A:s pull requests.
- C, dalmaraliabdi10-art: tester för T3. Granskar B:s test-PR.
- D, nkmchloe4-cmd: docs/fynd.md, README och tester för T4 och T5. Granskar C:s pull request.
- E, jelalqaiumi: tester för T6 och integrationstestet. Granskar D:s pull request.

Tidplan:
1. Klart: TripService, testbasen och docs/fynd.md finns på main.
2. Testplanen godkänns av gruppen och slås ihop.
3. Alla skriver sina tester i egna grenar och pull requests.
4. Lektion 7: F1 till F4 rättas.
5. 10 december: redovisning och opponering av Gruppen Atlaz .

## Regelverk

- GDPR Art. 32 (R4), bara behöriga får se kunduppgifter. Tekniskt val: kundlistan i API:et kräver nyckeln X-Api-Key. Bevis: testet GetAdminCustomers_WithoutKey_ReturnsUnauthorized ger 401.
- CE, maskindirektivet (C1), cykeln ska vara CE-märkt. Tekniskt val: vi testar inte cykeln, det gör tillverkaren. Bevis: tillverkarens EU-försäkran om överensstämmelse.
- Cyber Resilience Act (CRA1), förteckning över komponenter. Tekniskt val: alla paket har en fast version i .csproj-filerna. Bevis: .csproj-filerna visar till exempel xUnit 2.9.3 och Moq 4.21.0.

## Kriterier för klart

- Alla regler T1 till T6 har tester.
- dotnet test är grönt. Hoppade tester har ett fynd i docs/fynd.md.
- Alla fem har öppnat och granskat minst en pull request.
- Alla fem syns i git shortlog -sn.
