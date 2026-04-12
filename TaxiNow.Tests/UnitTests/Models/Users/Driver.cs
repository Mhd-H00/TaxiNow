using TaxiNow.Models;
using TaxiNow.Enums;

namespace TaxiNow.Tests.UnitTests.Models.Users;

public class DriverTests
{
    private Driver CreateTestDriver()
    {
        DriverId.TryParse("D001", out var driverId);
        return new Driver(driverId, "Test", "12345678", "t@t.no", Gender.Male);
    }

    [Fact]
    public void Driver_RatingAbove5_ThrowsException()
    {
        var driver = CreateTestDriver();
        Assert.Throws<ArgumentException>(() => driver.Rating = 6.0);
    }

    [Fact]
    public void Driver_RatingBelow0_ThrowsException()
    {
        var driver = CreateTestDriver();
        Assert.Throws<ArgumentException>(() => driver.Rating = -1.0);
    }

    [Fact]
    public void Driver_CanDrive_RequiresBothFlags()
    {
        var driver = CreateTestDriver();
        driver.IsOnDuty = true;
        driver.IsAvailable = true;
        driver.StartWorkDay();
        Assert.True(driver.CanDrive());
    }

    [Fact]
    public void Driver_CanDrive_ReturnsFalse_WhenNotAvailable()
    {
        var driver = CreateTestDriver();
        driver.IsOnDuty = true;
        driver.IsAvailable = false;
        Assert.False(driver.CanDrive());
    }

    [Fact]
    public void Driver_CanDrive_ReturnsFalse_WhenNotOnDuty()
    {
        var driver = CreateTestDriver();
        driver.IsOnDuty = false;
        driver.IsAvailable = true;
        Assert.False(driver.CanDrive());
    }

    [Fact]
    public void Driver_Blacklist_SetsIsBlackListedTrue()
    {
        var driver = CreateTestDriver();
        driver.Blacklist();
        Assert.True(driver.IsBlackListed);
    }

    [Fact]
    public void Driver_StartWorkDay_SetsIsOnDutyTrue()
    {
        var driver = CreateTestDriver();
        driver.StartWorkDay();
        Assert.True(driver.IsOnDuty);
    }

    [Fact]
    public void Driver_EndWorkDay_SetsIsOnDutyFalse()
    {
        var driver = CreateTestDriver();
        driver.StartWorkDay();
        driver.EndWorkDay();
        Assert.False(driver.IsOnDuty);
    }

    [Fact]
    public void Driver_DefaultRating_IsFive()
    {
        var driver = CreateTestDriver();
        Assert.Equal(5.0, driver.Rating);
    }

    [Fact]
    public void Driver_GetUserInfo_ContainsName()
    {
        var driver = CreateTestDriver();
        Assert.Contains("Test", driver.GetUserInfo());
    }
}