using Polisabroso.Shared.Time;

namespace Polisabroso.Menu.Tests;

public class BusinessClockTests
{
    [Theory]
    [InlineData("2027-01-03T03:59:59Z", "2027-01-02")]
    [InlineData("2027-01-03T04:00:00Z", "2027-01-03")]
    [InlineData("2027-07-03T03:59:59Z", "2027-07-02")]
    public void Today_ChangesAtDominicanMidnight(string utcNow, string expected)
    {
        var clock = new BusinessClock(new FixedTimeProvider(DateTimeOffset.Parse(utcNow)));

        Assert.Equal(DateOnly.Parse(expected), clock.Today);
    }
}
