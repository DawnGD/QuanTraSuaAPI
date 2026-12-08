using Microsoft.EntityFrameworkCore;

namespace QuanTraSuaAPI;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TraSua> TraSuas { get; set; }
    public DbSet<DanhMuc> DanhMucs { get; set; }
    public DbSet<TaiKhoan> TaiKhoans { get; set; }
}