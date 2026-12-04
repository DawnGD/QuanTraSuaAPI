namespace QuanTraSuaAPI;

public class TraSua
{
    public int Id { get; set; }           // Mã số món (1, 2, 3...)
    public string? TenMon { get; set; }     // Tên món
    public double GiaTien { get; set; }    // Giá bán
    public string? Size { get; set; }       // Size M hay L
}