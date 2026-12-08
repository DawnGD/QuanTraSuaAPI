using System.ComponentModel.DataAnnotations;

namespace QuanTraSuaAPI;

public class TaiKhoan
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
    public string? TenDangNhap { get; set; }

    [Required(ErrorMessage = "Mật khẩu không được để trống!")]
    public string? MatKhau { get; set; } // Trong Database sẽ lưu bản ĐÃ MÃ HÓA
}