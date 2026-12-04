using Microsoft.EntityFrameworkCore;
using QuanTraSuaAPI;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký Database SQLite (Dữ liệu sẽ lưu vào file QuanTraSua.db trên ổ cứng)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=QuanTraSua.db"));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Tự động tạo file Database QuanTraSua.db và tạo bảng nếu chưa có
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

