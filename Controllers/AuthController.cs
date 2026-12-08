using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace QuanTraSuaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    
    public const string SECRET_KEY = "DayLaChiaKhoaBiMatSieuDaiChoQuanTraSuaAPI2026!";

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("dang-ky")]
    public IActionResult DangKy([FromBody] TaiKhoan yeuCau)
    {
        if (_context.TaiKhoans.Any(t => t.TenDangNhap == yeuCau.TenDangNhap))
        {
            return BadRequest("Tên đăng nhập này đã có người sử dụng!");
        }

        yeuCau.MatKhau = BCrypt.Net.BCrypt.HashPassword(yeuCau.MatKhau);

        _context.TaiKhoans.Add(yeuCau);
        _context.SaveChanges();

        return StatusCode(201, new { thongBao = "Đăng ký tài khoản thành công!", tenDangNhap = yeuCau.TenDangNhap });
    }

    [HttpPost("dang-nhap")]
    public IActionResult DangNhap([FromBody] TaiKhoan yeuCau)
    {
        var taiKhoan = _context.TaiKhoans.FirstOrDefault(t => t.TenDangNhap == yeuCau.TenDangNhap);

        if (taiKhoan == null || !BCrypt.Net.BCrypt.Verify(yeuCau.MatKhau, taiKhoan.MatKhau))
        {
            return Unauthorized("Sai tên đăng nhập hoặc mật khẩu!");
        }

        var token = TaoJwtToken(taiKhoan);
        return Ok(new { thongBao = "Đăng nhập thành công!", token = token });
    }

    private string TaoJwtToken(TaiKhoan taiKhoan)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SECRET_KEY));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, taiKhoan.TenDangNhap ?? ""),
            new Claim("UserId", taiKhoan.Id.ToString())
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}