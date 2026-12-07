using CityBike.Core;

namespace CityBike.Tests;

public class TripLoggerTests
{
    [Fact]
    public void Describe_NullName_UsesUnknownCustomer()
    {
        var logger = new TripLogger();

        string result = logger.Describe(null, 120);

        Assert.Equal("okänd kund cyklade i 120 sekunder", result);
    }
}