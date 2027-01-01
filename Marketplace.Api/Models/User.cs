namespace Marketplace.Api.Models;

public class User
{
    public int Id { get; set; }
    public string name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "buyer";
}