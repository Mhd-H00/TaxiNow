using System.Linq.Expressions;
using TaxiNow.Models;
using TaxiNow.Enums;

namespace TaxiNow.Tests.UnitTests.Models.Users;

public class DriverTests
{


    [Fact]
    public void Driver_RatingAbove5_ThrowsException()
    {
        var driver = new Driver("Test", "12345678", "t@t.no", Gender.Male);
        Assert.Throws<ArgumentException>(() => driver.Rating = 6.0);
    }

    [Fact]
    public void Driver_CanDrive_RequiresBothFlags()
    {
        var driver = new Driver("Test", "12345678", "t@t.no", Gender.Male);
        driver.IsOnDuty = true;
        driver.IsAvailable = true;
        Assert.True(driver.CanDrive());

        driver.IsAvailable = false;
        Assert.False(driver.CanDrive());
    }
}
