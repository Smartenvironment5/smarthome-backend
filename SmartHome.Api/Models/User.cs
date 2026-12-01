using Microsoft.AspNetCore.Identity;

namespace SmartHome.Api.Models;

public class User : IdentityUser
{
	public DateTime Birthday { get; set; }
	public string Address { get; set; }
	
	public ICollection<Room> Rooms { get; set; }
}