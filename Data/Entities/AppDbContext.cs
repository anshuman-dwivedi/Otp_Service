using Microsoft.EntityFrameworkCore;
using OtpSsoAuth.Data.Entities;

namespace OtpSsoAuth.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<OtpEntry> Otps => Set<OtpEntry>();
}
