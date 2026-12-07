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
 
## Efter
Antal varningar: 7 (före 21)
 
## Kodtäckning
Före: 
Efter: 
 
## Reflektion