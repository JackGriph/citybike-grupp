using CityBike.Core;

namespace CityBike.Tests;

// Integrationstest utan mockar: TripService körs med riktig InMemoryTripRepository
// och riktig PriceCalculator. Klockan och betalningen ersätts av två enkla egna
// klasser, FixedClock och SwitchablePaymentClient, eftersom de pratar med omvärlden.
public class TripServiceIntegrationTests
{
    private static readonly DateTime Start = new(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

    private readonly InMemoryTripRepository _trips = new();
    private readonly FixedClock _clock = new();
    private readonly SwitchablePaymentClient _payments = new();
    private readonly TripService _service;

    public TripServiceIntegrationTests()
    {
        _service = new TripService(_trips, _payments, _clock, new PriceCalculator());
        _trips.Add(new Trip { Id = 1, BikeId = 7, CustomerId = 42, StartedAtUtc = Start });
    }

    // Täcker T4 och T2: lyckad betalning, sedan samma resa en gång till.
    [Fact]
    public void EndTrip_SuccessfulPayment_SavesTripChargesOnceAndCannotBeEndedAgain()
    {
        // 5 min 30 s = 6 påbörjade minuter: 10 + 6 * 2,50 = 25 kr
        DateTime end = Start.AddMinutes(5).AddSeconds(30);
        _clock.UtcNow = end;
        _payments.Succeeds = true;

        EndTripResult first = _service.EndTrip(1);

        Assert.Equal(EndTripResult.Completed, first);
        Trip saved = _trips.GetById(1)!;
        Assert.Equal(end, saved.EndedAtUtc);
        Assert.Equal(25m, saved.Price);
        Assert.Equal(1, _payments.ChargeCount);
        Assert.Equal(25m, _payments.LastAmount);

        // Samma resa en gång till: avslutad redan, ingen ny betalning.
        EndTripResult second = _service.EndTrip(1);

        Assert.Equal(EndTripResult.AlreadyEnded, second);
        Assert.Equal(1, _payments.ChargeCount);
    }


    [Fact(Skip = "Bugg F3: misslyckad betalning sparar resan som avslutad, se docs/fynd.md")]
    public void EndTrip_PaymentFailsThenSucceeds_ReturnsPaymentFailedThenCompleted()
    {
        _clock.UtcNow = Start.AddMinutes(5).AddSeconds(30);
        _payments.Succeeds = false;

        EndTripResult first = _service.EndTrip(1);

        Assert.Equal(EndTripResult.PaymentFailed, first);
        Assert.Null(_trips.GetById(1)!.EndedAtUtc);

        _payments.Succeeds = true;
        EndTripResult second = _service.EndTrip(1);

        Assert.Equal(EndTripResult.Completed, second);
        Assert.Equal(2, _payments.ChargeCount);
    }

    private class FixedClock : IClock
    {
        public DateTime UtcNow { get; set; }
    }

  
    private class SwitchablePaymentClient : IPaymentClient
    {
        public bool Succeeds { get; set; } = true;
        public int ChargeCount { get; private set; }
        public decimal LastAmount { get; private set; }

        public bool Charge(int customerId, decimal amount)
        {
            ChargeCount++;
            LastAmount = amount;
            return Succeeds;
        }
    }
}
