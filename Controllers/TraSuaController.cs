using Microsoft.AspNetCore.Mvc;

namespace QuanTraSuaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TraSuaController : ControllerBase
{
    // Người thủ kho Database
    private readonly AppDbContext _context;

    // Dependency Injection: Server tự động đưa "thủ kho" vào đây
    public TraSuaController(AppDbContext context)
    {
        _context = context;
    }

    // 1. LẤY TOÀN BỘ MENU TỪ DATABASE (GET)
    [HttpGet]
    public IActionResult LayTatCa()
    {
        var danhSach = _context.TraSuas.ToList();
        return Ok(danhSach);
    }

    // 2. LẤY MÓN THEO ID TỪ DATABASE (GET)
    [HttpGet("{id}")]
    public IActionResult LayTheoId(int id)
    {
        var mon = _context.TraSuas.Find(id);
        if (mon == null)
        {
            return NotFound($"Không tìm thấy món có ID = {id}!");
        }
        return Ok(mon);
    }

    // 3. THÊM MÓN MỚI VÀO DATABASE (POST)
    [HttpPost]
    public IActionResult ThemMonMoi([FromBody] TraSua monMoi)
    {
        _context.TraSuas.Add(monMoi); // Đưa vào danh sách chờ
        _context.SaveChanges();      // Ghi vĩnh viễn xuống ổ cứng!

        return StatusCode(201, monMoi);
    }

    // 4. XÓA MÓN KHỎI DATABASE (DELETE)
    [HttpDelete("{id}")]
    public IActionResult XoaMon(int id)
    {
        var mon = _context.TraSuas.Find(id);
        if (mon == null)
        {
            return NotFound($"Không tìm thấy món có ID = {id} để xóa!");
        }

        _context.TraSuas.Remove(mon); // Xóa khỏi danh sách
        _context.SaveChanges();       // Cập nhật lại Database trên ổ cứng!

        return Ok($"Đã xóa thành công món: {mon.TenMon}");
    }
}