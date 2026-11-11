namespace CoffeeNChill.Gateway.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Staff = "Staff";
    public const string Customer = "Customer";

    /// <summary>Roles allowed to change menu, orders and documents.</summary>
    public const string Privileged = "Admin,Staff";
}
