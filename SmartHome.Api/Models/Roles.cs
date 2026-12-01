namespace SmartHome.Api.Models;

public class Roles
{
	public static readonly string Admin = "Admin";
	public static readonly string Parent = "Parent";
	public static readonly string Child = "Child";

	public static readonly string[] all = [Admin, Parent, Child];
}