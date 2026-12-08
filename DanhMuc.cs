using System.ComponentModel.DataAnnotations;

namespace QuanTraSuaAPI;

public class DanhMuc
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên danh mục không được để trống!")]
    public string? TenDanhMuc { get; set; }
}