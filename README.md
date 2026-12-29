# 🧋 QuanTraSuaAPI - Hệ thống Backend Quản lý Quán Trà Sữa

Dự án RESTful Web API xây dựng bằng **ASP.NET Core** và **Entity Framework Core**, mô phỏng hệ thống quản lý thực đơn, danh mục và phân quyền bảo mật cho cửa hàng đồ uống.

## Công nghệ sử dụng (Tech Stack)
- **Framework:** ASP.NET Core Web API (.NET)
- **Ngôn ngữ:** C#
- **Cơ sở dữ liệu & ORM:** SQLite, Entity Framework Core (Code-First, LINQ)
- **Bảo mật (Security):** JWT (JSON Web Token) Authentication & Authorization, BCrypt Password Hashing
- **Kiểm thử API:** REST Client (`.http`)

## Các tính năng chính đã hoàn thiện
- **Quản lý Danh mục & Sản phẩm (CRUD):** Đầy đủ API Thêm, Xem, Sửa, Xóa với cấu trúc quan hệ 1 - Nhiều (`DanhMuc` - `TraSua`, sử dụng Khóa chính/Khóa ngoại và `INNER JOIN`).
- **Tìm kiếm, Lọc & Sắp xếp động:** Hỗ trợ truy vấn qua Query Parameters (`tuKhoa`, `giaToiDa`, `sapXep` tăng/giảm) sử dụng `IQueryable` tối ưu truy vấn SQL.
- **Kiểm tra dữ liệu (Validation):** Tự động kiểm tra đầu vào bằng Data Annotations (`[Required]`, `[Range]`), xử lý chuẩn các HTTP Status Code (`200`, `201`, `400`, `401`, `404`).
- **Xác thực & Phân quyền (Auth):**
  - Đăng ký tài khoản với mật khẩu được mã hóa bằng **BCrypt**.
  - Đăng nhập cấp phát thẻ **JWT Token**.
  - Bảo vệ các API quản trị (`POST`, `DELETE`) bằng `[Authorize]` (chặn người dùng chưa đăng nhập với mã `401 Unauthorized`).

## Danh sách API tiêu biểu (Endpoints)
| Phương thức | Đường dẫn | Mô tả | Yêu cầu Token |
| :--- | :--- | :--- | :---: |
| `POST` | `/api/auth/dang-ky` | Đăng ký tài khoản mới | Không |
| `POST` | `/api/auth/dang-nhap` | Đăng nhập & nhận JWT Token | Không |
| `GET` | `/api/danhmuc` | Lấy danh sách danh mục | Không |
| `POST` | `/api/danhmuc` | Thêm danh mục mới | Không |
| `GET` | `/api/trasua` | Lấy menu (hỗ trợ `?tuKhoa=...&giaToiDa=...&sapXep=tang`) | Không |
| `GET` | `/api/trasua/{id}` | Xem chi tiết 1 món theo ID | Không |
| `POST` | `/api/trasua` | Thêm món trà sữa mới | **Có (JWT)** |
| `DELETE` | `/api/trasua/{id}` | Xóa món trà sữa | **Có (JWT)** |

## Cách chạy dự án tại máy cá nhân
1. Clone dự án về máy.
2. Mở Terminal tại thư mục dự án và chạy lệnh:
   ```bash
   dotnet run

