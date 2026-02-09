namespace OtpSsoAuth.Data.Entities;

public class OtpEntry
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public string Otp { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
}
