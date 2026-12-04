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