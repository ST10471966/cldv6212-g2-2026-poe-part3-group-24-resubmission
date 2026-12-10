using System.ComponentModel.DataAnnotations;
using CoffeeNChill.Gateway.DTOs;

namespace CoffeeNChill.Gateway.Tests;

/// <summary>The same data annotations ASP.NET Core uses to return 400 before a request reaches storage.</summary>
public class DtoValidationTests
{
    private static bool IsValid(object dto) =>
        Validator.TryValidateObject(dto, new ValidationContext(dto), new List<ValidationResult>(), validateAllProperties: true);

    [Fact]
    public void Register_ValidCustomer_Passes() =>
        Assert.True(IsValid(new RegisterRequestDto("customer@coffeenchill.ac.za", "Password123!", "Test Customer", "Customer")));

    [Theory]
    [InlineData("not-an-email", "Password123!", "Test", "Customer")]   // bad email
    [InlineData("a@b.co", "short", "Test", "Customer")]                // password under 8 chars
    [InlineData("a@b.co", "Password123!", "Test", "SuperUser")]        // unknown role
    public void Register_InvalidInput_Fails(string email, string password, string name, string role) =>
        Assert.False(IsValid(new RegisterRequestDto(email, password, name, role)));

    [Theory]
    [InlineData("Received", true)]
    [InlineData("Collected", true)]
    [InlineData("Cancelled", false)]
    public void OrderStatus_OnlyLifecycleValuesAllowed(string status, bool expected) =>
        Assert.Equal(expected, IsValid(new UpdateOrderStatusRequestDto("ORD-1", status)));

    [Fact]
    public void PlaceOrder_NegativeTotal_Fails() =>
        Assert.False(IsValid(new PlaceOrderRequestDto(null, "Thandi", new List<string> { "HD-001" }, -5m)));

    [Fact]
    public void CreateMenuItem_SkuWithSlash_Fails() =>
        Assert.False(IsValid(new CreateMenuItemRequestDto("Hot Drinks", "HD/001", "Cappuccino", null, 35.5)));
}
