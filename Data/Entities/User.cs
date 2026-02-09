namespace OtpSsoAuth.Data.Entities;

public class User
{
	public int Id { get; set; }
	public string Email { get; set; } = null!;
	public string Provider { get; set; } = null!; // Google
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}