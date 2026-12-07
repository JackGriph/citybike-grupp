using CityBike.Core;
using Moq;

namespace CityBike.Tests;

// T1: En okänd resa ger TripNotFound och ingen betalning.
// T2: En resa som redan är avslutad ger AlreadyEnded och ingen betalning.
public class TripServiceT1T2Tests : TripServiceTestBase
{
    [Fact]
    public void EndTrip_UnknownTrip_ReturnsTripNotFound()
    {
        Trips.Setup(r => r.GetById(99)).Returns((Trip?)null);
        GivenNow(TimeSpan.FromMinutes(10));

        EndTripResult result = Service.EndTrip(99);

        Assert.Equal(EndTripResult.TripNotFound, result);
    }

    [Fact]
    public void EndTrip_UnknownTrip_DoesNotChargeOrSave()
    {
        Trips.Setup(r => r.GetById(99)).Returns((Trip?)null);
        GivenNow(TimeSpan.FromMinutes(10));

        Service.EndTrip(99);

        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
        Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never());
    }

    [Fact]
    public void EndTrip_AlreadyEndedTrip_ReturnsAlreadyEnded()
    {
        Trip trip = GivenTrip();
        trip.EndedAtUtc = Start.AddMinutes(10);
        trip.Price = 35m;
        GivenNow(TimeSpan.FromMinutes(20));
        Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(true);

        EndTripResult result = Service.EndTrip(1);

        Assert.Equal(EndTripResult.AlreadyEnded, result);
    }

    [Fact]
    public void EndTrip_AlreadyEndedTrip_DoesNotChargeOrSave()
    {
        Trip trip = GivenTrip();
        trip.EndedAtUtc = Start.AddMinutes(10);
        trip.Price = 35m;
        GivenNow(TimeSpan.FromMinutes(20));
        Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(true);

        Service.EndTrip(1);

        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
        Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never());
    }
}
