using System.Linq.Expressions;
using TaxiNow.Models;

namespace TaxiNow.Tests.UnitTests.Models.Users;

public class CustomerTests
{
    [Fact]
    public void Customer_EmptyName_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Customer("", "12345678", "t@t.no"));
    }

    [Fact]
    public void Customer_InvalidEmail_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Customer("Test", "12345678", "invalidemail"));
    }

    [Fact]
    public void Customer_ShortPhone_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Customer("Test", "123", "t@t.no"));
    }
}