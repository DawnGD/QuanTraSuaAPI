using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace QuanTraSuaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TraSuaController : ControllerBase
{
    private readonly AppDbContext _context;

    public TraSuaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize]
    public IActionResult LayTatCa(
        [FromQuery] string? tuKhoa,
        [FromQuery] double? giaToiDa,
        [FromQuery] string? sapXep)
    {
        var truyVan = _context.TraSuas.Include(ts => ts.DanhMuc).AsQueryable();

        if (!string.IsNullOrEmpty(tuKhoa))
        {
            truyVan = truyVan.Where(ts => ts.TenMon != null && ts.TenMon.Contains(tuKhoa));
        }

        if (giaToiDa.HasValue)
        {
            truyVan = truyVan.Where(ts => ts.GiaTien <= giaToiDa.Value);
        }

        if (sapXep == "tang")
        {
            truyVan = truyVan.OrderBy(ts => ts.GiaTien);
        }
        else if (sapXep == "giam")
        {
            truyVan = truyVan.OrderByDescending(ts => ts.GiaTien);
        }

        var ketQua = truyVan.ToList();
        return Ok(ketQua);
    }

    [HttpGet("{id}")]
    [Authorize]
    public IActionResult LayTheoId(int id)
    {
        var mon = _context.TraSuas.Find(id);
        if (mon == null)
        {
            return NotFound($"Không tìm thấy món có ID = {id}!");
        }
        return Ok(mon);
    }

    [HttpPost]
    [Authorize]
    public IActionResult ThemMonMoi([FromBody] TraSua monMoi)
    {
        var danhMucTonTai = _context.DanhMucs.Find(monMoi.DanhMucId);
        if (danhMucTonTai == null)
        {
            return BadRequest($"Lỗi: Danh mục có ID = {monMoi.DanhMucId} không tồn tại!");
        }

        _context.TraSuas.Add(monMoi);
        _context.SaveChanges();

        return StatusCode(201, monMoi);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public IActionResult XoaMon(int id)
    {
        var mon = _context.TraSuas.Find(id);
        if (mon == null)
        {
            return NotFound($"Không tìm thấy món có ID = {id} để xóa!");
        }

        _context.TraSuas.Remove(mon);
        _context.SaveChanges();

        return Ok($"Đã xóa thành công món: {mon.TenMon}");
    }
}