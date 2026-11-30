using SmartHome.Api.Models;

public class Room
{
    public int Id { get; set; }
    public string? ApiLink { get; set; }
    
    public int UserId { get; set; }
    public User User { get; set; }
}