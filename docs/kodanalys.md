# Kodanalys av CityBike.Core
 
## Före
Antal varningar: 21
 
## Prioritering
Regel-id: CS8602
Var: TripLogger.Describe, rad 10
Vad det betyder: customerName kan vara null, men Trim() anropas ändå. 
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Ger NullReferenceException när en kund saknar namn. Kan krascha på riktigt.

Regel-id: CA2201
Var: TripLogger.Fail, rad 29
Vad det betyder: Koden kastar den allmänna typen Exception.
Beslut: åtgärda
Skäl: Den som anropar kan inte skilja just det här felet från andra fel.

Regel-id: CA1031
Var: TripLogger.ParseSeconds, rad 21
Vad det betyder: catch (Exception) fångar alla undantag, även sådana som borde synas.
Beslut: åtgärda
Skäl: Döljer riktiga fel. int.TryParse gör samma sak utan catch.

Regel-id: CA1305
Var: TripLogger, rad 11 och 19
Vad det betyder: string.Format och int.Parse beror på datorns språkinställning.
Beslut: åtgärda
Skäl: Samma kod kan ge olika resultat på olika servrar.

Regel-id: CA1051
Var: TripLogger.LastMessage, rad 5
Vad det betyder: Ett publikt fält som vem som helst kan ändra.
Beslut: åtgärda
Skäl: Fältet ska bara kunna sättas inifrån klassen.

Regel-id: CA1822
Var: PriceCalculator, AgeValidator, EmailValidator, ReceiptHelper och TripLogger
Vad det betyder: Metoden använder inga instansdata och kan göras static.
Beslut: undertrycka
Skäl: Bryter inget. Att göra metoderna static skulle kräva att alla tester skrivs om. Därför sänker vi allvarlighetsgraden till suggestion i .editorconfig i stället för att ändra koden.

Regel-id: CS0219
Var: TripLogger.Describe
Vad det betyder: Variabeln unused får ett värde men används aldrig.
Beslut: åtgärda
Skäl: Död kod som gör metoden svårare att läsa. Raden togs bort.

Regel-id: CA1062
Var: TripLogger.Describe och InMemoryTripRepository (Add, Save)
Vad det betyder: Ett argument används utan att först kontrolleras mot null.
Beslut: åtgärda i TripLogger, planera i InMemoryTripRepository
Skäl: I TripLogger försvann varningen när CS8602 rättades. InMemoryTripRepository används bara i tester och rörs inte förrän TripService rättas i lektion 7.

Regel-id: CA1307
Var: EmailValidator (3) och ReceiptHelper (1)
Vad det betyder: Contains och IndexOf anropas utan StringComparison.
Beslut: planera
Skäl: Sökningarna gäller tecken som @ och punkt, där resultatet blir rätt oavsett jämförelse. Det gör koden tydligare men rättar inget fel.

Regel-id: CA1847
Var: ReceiptHelper
Vad det betyder: string.Contains(string) används för ett enda tecken, där Contains(char) är snabbare.
Beslut: planera
Skäl: Liten prestandavinst i en metod som anropas sällan. Kan rättas tillsammans med CA1307.
 
## Efter
Antal varningar: 7 (före 21)
 
## Kodtäckning
Summary
  Generated on: 07/12/2026 - 5:42:18 PM
  Coverage date: 07/12/2026 - 5:41:24 PM
  Parser: Cobertura
  Assemblies: 1
  Classes: 11
  Files: 11
  Line coverage: 96.4%
  Covered lines: 163
  Uncovered lines: 6
  Coverable lines: 169
  Total lines: 286
  Branch coverage: 93.5% (58 of 62)
  Covered branches: 58
  Total branches: 62
  Method coverage: 92% (23 of 25)
  Full method coverage: 88% (22 of 25)
  Covered methods: 23
  Fully covered methods: 22
  Total methods: 25

CityBike.Core                            96.4%
  CityBike.Core.AgeValidator              100%
  CityBike.Core.Bike                      100%
  CityBike.Core.BookingService            100%
  CityBike.Core.EmailValidator            100%
  CityBike.Core.InMemoryTripRepository    100%
  CityBike.Core.PriceCalculator          72.7%
  CityBike.Core.ReceiptHelper             100%
  CityBike.Core.SystemClock                 0%
  CityBike.Core.Trip                      100%
  CityBike.Core.TripLogger                100%
  CityBike.Core.TripService              92.8%
 
## Reflektion
Viktigast var CS8602, eftersom Describe kraschade när kundnamnet saknades. Minst användbar var CA1822, som stod för 6 av 21 varningar utan att peka på något riktigt fel. Täckningen visade att nästan all kod körs, men inte att testerna är bra. PriceCalculator låg till exempel på 72,7 %, men de tre otäckta raderna var const-deklarationer som coverlet räknar men som aldrig körs. Själva metoden Calculate var helt täckt. Analysen borde köras automatiskt vid varje pull request.