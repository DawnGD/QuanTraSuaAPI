using System.ComponentModel.DataAnnotations;

namespace QuanTraSuaAPI;

public class TraSua
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên món không được để trống!")]
    public string? TenMon { get; set; }

    [Range(1000, 1000000, ErrorMessage = "Giá tiền phải từ 1.000đ đến 1.000.000đ!")]
    public double GiaTien { get; set; }

    public string? Size { get; set; }

    public int DanhMucId { get; set; }

    public DanhMuc? DanhMuc { get; set; }
}