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

    [Theory]
    [InlineData("90", 90)]
    [InlineData("abc", 0)]
    [InlineData("", 0)]
    public void ParseSeconds_ReturnsNumberOrZero(string text, int expected)
    {
        var logger = new TripLogger();

        int result = logger.ParseSeconds(text);

        Assert.Equal(expected, result);
    }

        [Fact]
    public void Fail_ThrowsInvalidOperationException()
    {
        var logger = new TripLogger();

        Assert.Throws<InvalidOperationException>(() => logger.Fail());
    }
}