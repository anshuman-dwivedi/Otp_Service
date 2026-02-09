using OtpSsoAuth.Data;
using OtpSsoAuth.Data.Entities;

namespace OtpSsoAuth.AuthService;

public class OtpService
{
	private readonly AppDbContext _db;

	public OtpService(AppDbContext db)
	{
		_db = db;
	}

	public async Task<string> GenerateOtpAsync(string email)
	{
		var otp = Random.Shared.Next(100000, 999999).ToString();

		_db.Otps.Add(new OtpEntry
		{
			Email = email,
			Otp = otp,
			ExpiresAt = DateTime.UtcNow.AddMinutes(5)
		});

		await _db.SaveChangesAsync();
		return otp;
	}

	public async Task<bool> ValidateOtpAsync(string email, string otp)
	{
		var entry = _db.Otps
			.FirstOrDefault(x => x.Email == email && x.Otp == otp);

		if (entry == null || entry.ExpiresAt < DateTime.UtcNow)
			return false;

		_db.Otps.Remove(entry);
		await _db.SaveChangesAsync();
		return true;
	}
}
