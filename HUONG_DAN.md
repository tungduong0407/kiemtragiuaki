# Hướng Dẫn Chạy Và Thuyết Minh Project

## 1. Chuẩn bị

Cần cài:

- Visual Studio có workload ASP.NET.
- .NET SDK 10.
- SQL Server đang chạy.

Project đang cấu hình kết nối SQL Server bằng Windows Authentication:

```json
"BookManagementConnection": "Server=localhost;Database=BookManagement;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=30;"
```

Nếu máy dùng SQL Server instance khác, sửa `Server=` trong `BUOI6/appsettings.json`.

Ví dụ:

```json
"Server=localhost\\MSSQLSERVER01;Database=BookManagement;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=30;"
```

## 2. Chạy project

### Cách 1: Visual Studio

1. Mở project trong Visual Studio.
2. Chọn profile `http` hoặc `BUOI6.csproj`.
3. Bấm Run.
4. Mở URL:

```text
http://localhost:5080/Book
```

### Cách 2: Terminal

```powershell
cd C:\Users\ADMIN\source\repos\ORM\BUOI6
dotnet restore
dotnet run --launch-profile http
```

Không chạy trực tiếp file `.exe` trong `bin\Debug\net10.0`.

## 3. Nội dung demo video

Khi quay video thuyết minh, nên trình bày theo thứ tự:

1. Mở `appsettings.json`, giải thích connection string SQL Server.
2. Mở `Program.cs`, giải thích đăng ký `BookManagementDbContext` và `BookRepository`.
3. Mở `BookManagementDbContext.cs`, giải thích `DbSet<Book>`.
4. Mở `BookRepository.cs`, giải thích các hàm CRUD dùng Entity Framework Core.
5. Chạy web, vào `/Book`.
6. Demo thêm sách.
7. Demo sửa sách.
8. Demo xem chi tiết.
9. Demo xóa sách.
10. Mở SQL Server kiểm tra dữ liệu trong bảng `Book`.

## 4. Giải thích yêu cầu đề bài

### Tạo database và table Book

File `BUOI6/Data/DbInitializer.cs` tự động tạo:

- Database: `BookManagement`
- Table: `Book`

Khi app chạy lần đầu, nếu database hoặc table chưa tồn tại thì code sẽ tự tạo.

### CRUD Book trong web ASP.NET

CRUD được xử lý trong:

- `BUOI6/Controllers/BookController.cs`
- `BUOI6/Repositories/BookRepository.cs`
- `BUOI6/Views/Book`

Các chức năng:

- Create: thêm sách.
- Read: xem danh sách và chi tiết.
- Update: sửa thông tin sách.
- Delete: xóa sách.

### Sử dụng ORM

Project dùng Entity Framework Core làm ORM. Code không viết trực tiếp các câu SQL CRUD trong repository, mà thao tác qua `_context.Books`.

Ví dụ:

```csharp
_context.Books.Add(book);
await _context.SaveChangesAsync();
```

Entity Framework Core sẽ tự sinh câu SQL tương ứng để lưu vào SQL Server.

## 5. Các trang chính

| URL | Mô tả |
| --- | --- |
| `/Book` | Danh sách sách |
| `/Book/Create` | Thêm mới |
| `/Book/Edit/{id}` | Sửa |
| `/Book/Detail/{id}` | Chi tiết |
| `/Book/Delete/{id}` | Xác nhận xóa |
