using CityBike.Core;
using Moq;

namespace CityBike.Tests;

// Integrationstest: TripService med riktig InMemoryTripRepository och riktig PriceCalculator.
// Bara klockan och betalningen är fejkade, eftersom de pratar med omvärlden.
public class TripServiceIntegrationTests
{
    private static readonly DateTime Start = new(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

    private readonly InMemoryTripRepository _trips = new();
    private readonly Mock<IPaymentClient> _payments = new();
    private readonly Mock<IClock> _clock = new();
    private readonly TripService _service;

    public TripServiceIntegrationTests()
    {
        _service = new TripService(_trips, _payments.Object, _clock.Object, new PriceCalculator());
        _trips.Add(new Trip { Id = 1, BikeId = 7, CustomerId = 42, StartedAtUtc = Start });
    }

    [Fact]
    public void EndTrip_FullFlow_SavesTripChargesOnceAndCannotBeEndedAgain()
    {
        // 5 min 30 s = 6 påbörjade minuter: 10 + 6 * 2,50 = 25 kr
        DateTime end = Start.AddMinutes(5).AddSeconds(30);
        _clock.Setup(c => c.UtcNow).Returns(end);
        _payments.Setup(p => p.Charge(42, 25m)).Returns(true);

        EndTripResult first = _service.EndTrip(1);

        Assert.Equal(EndTripResult.Completed, first);
        Trip saved = _trips.GetById(1)!;
        Assert.Equal(end, saved.EndedAtUtc);
        Assert.Equal(25m, saved.Price);
        _payments.Verify(p => p.Charge(42, 25m), Times.Once());

        // Samma resa en gång till: avslutad redan, ingen ny betalning.
        EndTripResult second = _service.EndTrip(1);

        Assert.Equal(EndTripResult.AlreadyEnded, second);
        _payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Once());
    }
}
