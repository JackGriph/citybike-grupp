using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

public class TripServiceT4T5Tests : TripServiceTestBase
{
    [Fact]
    public void EndTrip_SuccessfulPayment_ReturnsCompleted()
    {
        GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
        Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(true);

        EndTripResult result = Service.EndTrip(1);

        Assert.Equal(EndTripResult.Completed, result);
    }

    [Fact]
    public void EndTrip_SuccessfulPayment_SavesTripWithEndTimeAndPrice()
    {
        GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
        Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(true);

        Service.EndTrip(1);

        Trips.Verify(r => r.Save(It.Is<Trip>(t =>
            t.EndedAtUtc == Start.AddMinutes(18) && t.Price == 55m)), Times.Once);
    }

    [Fact]
    public void EndTrip_SuccessfulPayment_ChargesExactlyOnce()
    {
        GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
        Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(true);

        Service.EndTrip(1);

        Payments.Verify(p => p.Charge(42, 55m), Times.Once);
    }

    [Fact]
    public void EndTrip_FailedPayment_ReturnsPaymentFailed()
    {
        GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
        Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(false);

        EndTripResult result = Service.EndTrip(1);

        Assert.Equal(EndTripResult.PaymentFailed, result);
    }

    [Fact(Skip = "Bugg F3: resan sparas som avslutad trots misslyckad betalning, se docs/fynd.md")]
    public void EndTrip_FailedPayment_DoesNotSaveTripAsEnded()
    {
        Trip trip = GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
        Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(false);

        Service.EndTrip(1);

        Trips.Verify(r => r.Save(It.Is<Trip>(t => t.EndedAtUtc != null)), Times.Never);
        Assert.Null(trip.EndedAtUtc);
    }
}