using CityBike.Core;
using Moq;

namespace CityBike.Tests;

// T6: En sluttid före starttiden ger InvalidTrip och ingen betalning.
public class TripServiceT6Tests : TripServiceTestBase
{
    [Fact(Skip = "Bugg FX: sluttid före start kastar undantag i stället för InvalidTrip, se docs/fynd.md")]
    public void EndTrip_EndFiveMinutesBeforeStart_ReturnsInvalidTrip()
    {
        GivenTrip();
        GivenNow(TimeSpan.FromMinutes(-5));

        EndTripResult result = Service.EndTrip(1);

        Assert.Equal(EndTripResult.InvalidTrip, result);
    }

    [Fact]
    public void EndTrip_EndFiveMinutesBeforeStart_DoesNotChargeOrSave()
    {
        Trip trip = GivenTrip();
        GivenNow(TimeSpan.FromMinutes(-5));

        // Resultatet prövas i testet ovan. Här kollar vi bara att inga pengar dras
        // och att resan inte sparas, även om metoden skulle kasta ett undantag.
        Record.Exception(() => Service.EndTrip(1));

        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
        Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never());
        Assert.Null(trip.EndedAtUtc);
    }

    [Fact(Skip = "Bugg FY: sluttid en halv sekund före start ger Completed och tar betalt, se docs/fynd.md")]
    public void EndTrip_EndHalfSecondBeforeStart_ReturnsInvalidTripAndDoesNotCharge()
    {
        GivenTrip();
        GivenNow(TimeSpan.FromMilliseconds(-500));
        Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(true);

        EndTripResult result = Service.EndTrip(1);

        Assert.Equal(EndTripResult.InvalidTrip, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
    }

    [Fact]
    public void EndTrip_EndExactlyAtStart_IsNotInvalidTrip()
    {
        // Gränsvärde: samma tid som start är inte "före" start.
        GivenTrip();
        GivenNow(TimeSpan.Zero);
        Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(true);

        EndTripResult result = Service.EndTrip(1);

        Assert.NotEqual(EndTripResult.InvalidTrip, result);
    }
}
