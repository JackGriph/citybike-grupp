using CityBike.Core;
using Moq;

namespace CityBike.Tests;

// T3: Priset följer P1 till P3 för tiden mellan start och nu.
// En påbörjad minut räknas även om det bara är en del av en sekund.
// P1: upplåsning 10 kr. P2: 2,50 kr per påbörjad minut. P3: högst 250 kr.
public class TripServiceT3Tests : TripServiceTestBase
{
    [Theory]
    [InlineData(0, 10.00)]          // 0 s: ingen påbörjad minut, bara upplåsning
    [InlineData(500, 12.50, Skip = "Bugg F4: sekundbråk räknas inte som påbörjad minut, se docs/fynd.md")]  // 0,5 s: sekundbråk räknas som påbörjad minut
    [InlineData(59_000, 12.50)]     // 59 s: 1 påbörjad minut
    [InlineData(60_000, 12.50)]     // 60 s: exakt 1 minut
    [InlineData(60_500, 15.00, Skip = "Bugg F4: sekundbråk räknas inte som påbörjad minut, se docs/fynd.md")] // 60,5 s: sekundbråk efter hel minut ger 2 minuter
    [InlineData(61_000, 15.00)]     // 61 s: 2 påbörjade minuter
    [InlineData(1_080_000, 55.00)]  // 1080 s = 18 min: 10 + 18 x 2,50
    [InlineData(5_700_000, 247.50)] // 95 min: 10 + 95 x 2,50, precis under taket
    [InlineData(5_760_000, 250.00)] // 96 min: exakt maxpris
    [InlineData(5_820_000, 250.00)] // 97 min: maxpriset gäller
    [InlineData(6_000_000, 250.00)] // 100 min: 10 + 250 = 260, taket P3 ger 250
    public void EndTrip_PriceFollowsP1ToP3(int milliseconds, double expectedPrice)
    {
        // Arrange
        var trip = GivenTrip();
        GivenNow(TimeSpan.FromMilliseconds(milliseconds));
        Payments.Setup(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>())).Returns(true);
        var expected = (decimal)expectedPrice;

        // Act
        Service.EndTrip(trip.Id);

        // Assert
        Assert.Equal(expected, trip.Price);
        Payments.Verify(p => p.Charge(trip.CustomerId, expected), Times.Once);
    }
}