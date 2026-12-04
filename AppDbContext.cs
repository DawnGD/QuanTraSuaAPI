using Microsoft.EntityFrameworkCore;

namespace QuanTraSuaAPI;

// Kế thừa DbContext để biến class này thành "Người quản lý Database"
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Khai báo bảng TraSuas trong Database (dựa trên khuôn TraSua.cs)
    public DbSet<TraSua> TraSuas { get; set; }
}