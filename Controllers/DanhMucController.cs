using Microsoft.AspNetCore.Mvc;

namespace QuanTraSuaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DanhMucController : ControllerBase
{
    private readonly AppDbContext _context;

    public DanhMucController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult LayTatCa()
    {
        return Ok(_context.DanhMucs.ToList());
    }

    [HttpPost]
    public IActionResult ThemDanhMuc([FromBody] DanhMuc danhMucMoi)
    {
        _context.DanhMucs.Add(danhMucMoi);
        _context.SaveChanges();
        return StatusCode(201, danhMucMoi);
    }
}