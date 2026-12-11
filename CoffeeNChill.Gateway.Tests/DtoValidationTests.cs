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
        Assert.True(IsValid(new RegisterRequestDto
        {
            Email = "customer@coffeenchill.ac.za", Password = "Password123!", FullName = "Test Customer", Role = "Customer"
        }));

    [Theory]
    [InlineData("not-an-email", "Password123!", "Test", "Customer")]   // bad email
    [InlineData("a@b.co", "short", "Test", "Customer")]                // password under 8 chars
    [InlineData("a@b.co", "Password123!", "Test", "SuperUser")]        // unknown role
    public void Register_InvalidInput_Fails(string email, string password, string name, string role) =>
        Assert.False(IsValid(new RegisterRequestDto { Email = email, Password = password, FullName = name, Role = role }));

    [Theory]
    [InlineData("Received", true)]
    [InlineData("Collected", true)]
    [InlineData("Cancelled", false)]
    public void OrderStatus_OnlyLifecycleValuesAllowed(string status, bool expected) =>
        Assert.Equal(expected, IsValid(new UpdateOrderStatusRequestDto { OrderId = "ORD-1", Status = status }));

    [Fact]
    public void PlaceOrder_NegativeTotal_Fails() =>
        Assert.False(IsValid(new PlaceOrderRequestDto
        {
            CustomerName = "Thandi", SelectedItemSKUs = new List<string> { "HD-001" }, TotalPrice = -5m
        }));

    [Fact]
    public void CreateMenuItem_SkuWithSlash_Fails() =>
        Assert.False(IsValid(new CreateMenuItemRequestDto
        {
            Category = "Hot Drinks", Sku = "HD/001", Name = "Cappuccino", Price = 35.5
        }));
}
