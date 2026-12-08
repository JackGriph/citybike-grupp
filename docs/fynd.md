# Fynd

## F1: Sluttid före start kraschar i stället för InvalidTrip
Regel: T6
Hittat av: Jelal (E)
Test: TripServiceT6Tests.EndTrip_EndFiveMinutesBeforeStart_ReturnsInvalidTrip
Beskrivning: När sluttiden är 5 minuter före starttiden kastar EndTrip ett ArgumentOutOfRangeException i stället för att returnera InvalidTrip. Ingen betalning görs.
Allvar: medel
Status: öppen

## F2: Sluttid strax före start ger Completed och tar betalt
Regel: T6
Hittat av: Jelal (E)
Test: TripServiceT6Tests.EndTrip_EndHalfSecondBeforeStart_ReturnsInvalidTripAndDoesNotCharge
Beskrivning: När sluttiden är en halv sekund före starttiden avrundas tiden till 0 sekunder. EndTrip returnerar Completed och kunden debiteras 10 kr för en ogiltig resa.
Allvar: hög
Status: öppen

## F3: Misslyckad betalning sparar resan som avslutad
Regel: T5
Hittat av: Jelal (E)
Test: TripServiceIntegrationTests.EndTrip_PaymentFailsThenSucceeds_ReturnsPaymentFailedThenCompleted
Test: (enhetstest) TripServiceT4T5Tests.EndTrip_FailedPayment_DoesNotSaveTripAsEnded, hittat av Chloe (D)
Beskrivning: När betalningen misslyckas sparas resan ändå med sluttid och pris. Ett nytt försök ger AlreadyEnded i stället för Completed, så resan kan inte betalas och avslutas igen.
Allvar: hög
Status: öppen

