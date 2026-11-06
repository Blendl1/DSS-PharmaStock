namespace PharmaStock.Application.Auth;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Pharmacist = "Pharmacist";
    public const string Employee = "Employee";

    /// <summary>For [Authorize(Roles = ...)]: users allowed to change catalog, supply and stock data.</summary>
    public const string Managers = Admin + "," + Pharmacist;

    public static readonly string[] All = [Admin, Pharmacist, Employee];
}
