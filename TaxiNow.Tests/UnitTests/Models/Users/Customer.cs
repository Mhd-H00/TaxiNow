using TaxiNow.Models;
using TaxiNow.Enums;

namespace TaxiNow.Tests.UnitTests.Models.Users;

public class CustomerTests
{
    private Customer CreateTestCustomer()
    {
        CustomerId.TryParse("C001", out var customerId);
        return new Customer(customerId, "Test", "12345678", "test@test.no");
    }

    [Fact]
    public void Customer_EmptyName_ThrowsException()
    {
        CustomerId.TryParse("C001", out var customerId);
        Assert.Throws<ArgumentException>(() =>
            new Customer(customerId, "", "12345678", "t@t.no"));
    }

    [Fact]
    public void Customer_NullName_ThrowsArgumentNullException()
    {
        CustomerId.TryParse("C001", out var customerId);
        Assert.Throws<ArgumentNullException>(() =>
            new Customer(customerId, null!, "12345678", "t@t.no"));
    }

    [Fact]
    public void Customer_InvalidEmail_ThrowsException()
    {
        CustomerId.TryParse("C001", out var customerId);
        Assert.Throws<ArgumentException>(() =>
            new Customer(customerId, "Test", "12345678", "invalidemail"));
    }

    [Fact]
    public void Customer_ShortPhone_ThrowsException()
    {
        CustomerId.TryParse("C001", out var customerId);
        Assert.Throws<ArgumentException>(() =>
            new Customer(customerId, "Test", "123", "t@t.no"));
    }

    [Fact]
    public void Customer_CanBookTrip_WhenNotBlacklisted()
    {
        var customer = CreateTestCustomer();
        Assert.True(customer.CanBookTrip());
    }

    [Fact]
    public void Customer_CannotBookTrip_WhenBlacklisted()
    {
        var customer = CreateTestCustomer();
        customer.Blacklist();
        Assert.False(customer.CanBookTrip());
    }

    [Fact]
    public void Customer_AddLoyaltyPoints_IncreasesPoints()
    {
        var customer = CreateTestCustomer();
        customer.AddLoyaltyPoints();
        Assert.Equal(10, customer.LoyaltyPoints);
    }

    [Fact]
    public void Customer_AddAllergy_AddsSuccessfully()
    {
        var customer = CreateTestCustomer();
        customer.AddAllergy(AllergyType.Perfume);
        Assert.True(customer.HasAllergy(AllergyType.Perfume));
    }

    [Fact]
    public void Customer_AddDuplicateAllergy_NotAddedTwice()
    {
        var customer = CreateTestCustomer();
        customer.AddAllergy(AllergyType.Smoke);
        customer.AddAllergy(AllergyType.Smoke);
        Assert.Single(customer.GetAllergies());
    }

    [Fact]
    public void Customer_DefaultTaxiType_IsStandard()
    {
        var customer = CreateTestCustomer();
        Assert.Equal(TaxiType.Standard, customer.PreferredTaxiType);
    }
}