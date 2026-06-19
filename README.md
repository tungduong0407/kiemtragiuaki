# BUOI6 - Bài tập kết nối ORM 1

Ứng dụng ASP.NET Core MVC quản lý sách, kết nối SQL Server bằng Entity Framework Core và Repository Pattern.

## Yêu cầu đề bài

Đề bài yêu cầu:

- Tạo database và table `Book` trong SQL Server.
- Thực hiện chức năng CRUD Book trong project web ASP.NET.
- Sửa `BookRepository.cs` để sử dụng ORM, cụ thể là Entity Framework Core, để truy vấn cơ sở dữ liệu và thực hiện CRUD.
- Nộp code GitHub kèm video thuyết minh.

## Mức độ đáp ứng

Project đã đáp ứng các yêu cầu trên:

| Yêu cầu | Phần code thực hiện |
| --- | --- |
| Tạo database `BookManagement` | `BUOI6/Data/DbInitializer.cs` |
| Tạo table `Book` | `BUOI6/Data/DbInitializer.cs` |
| Kết nối SQL Server | `BUOI6/appsettings.json`, `BUOI6/Program.cs` |
| ORM Entity Framework Core | `BUOI6/Data/BookManagementDbContext.cs`, `BUOI6/Repositories/BookRepository.cs` |
| CRUD Book | `BUOI6/Controllers/BookController.cs`, `BUOI6/Repositories/BookRepository.cs`, `BUOI6/Views/Book/*` |

## Công nghệ sử dụng

- ASP.NET Core MVC
- .NET 10
- Entity Framework Core
- SQL Server
- Repository Pattern
- Bootstrap

## Cấu hình kết nối SQL Server

File cấu hình:

```text
BUOI6/appsettings.json
```

Connection string hiện tại:

```json
"ConnectionStrings": {
  "BookManagementConnection": "Server=localhost;Database=BookManagement;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=30;"
}
```

Nếu SQL Server của máy khác không dùng default instance `localhost`, đổi phần `Server=` theo instance đang chạy. Ví dụ:

```json
"BookManagementConnection": "Server=localhost\\MSSQLSERVER01;Database=BookManagement;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=30;"
```

Hoặc:

```json
"BookManagementConnection": "Server=LAPTOP-A35QAU10\\MSSQLSERVER01;Database=BookManagement;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=30;"
```

## Cách chạy project

### Chạy bằng Visual Studio

1. Mở solution/project trong Visual Studio.
2. Chọn profile chạy `http` hoặc `BUOI6.csproj`.
3. Bấm nút Run.
4. Mở trình duyệt:

```text
http://localhost:5080/Book
```

### Chạy bằng terminal

```powershell
cd C:\Users\ADMIN\source\repos\ORM\BUOI6
dotnet restore
dotnet run --launch-profile http
```

Sau đó mở:

```text
http://localhost:5080/Book
```

Lưu ý: không chạy trực tiếp file `.exe` trong thư mục `bin\Debug\net10.0`, vì khi đó ứng dụng có thể không đọc đúng `wwwroot` và profile chạy.

## Database và dữ liệu mẫu

Khi ứng dụng khởi động, `DbInitializer.Initialize(app.Configuration)` sẽ tự động:

1. Kết nối SQL Server.
2. Tạo database `BookManagement` nếu chưa có.
3. Tạo table `Book` nếu chưa có.
4. Thêm 3 quyển sách mẫu nếu bảng đang trống.

Table `Book` gồm các cột:

| Cột | Kiểu dữ liệu | Ghi chú |
| --- | --- | --- |
| `Id` | `INT IDENTITY` | Khóa chính |
| `Title` | `NVARCHAR(200)` | Tên sách |
| `Author` | `NVARCHAR(100)` | Tác giả |
| `Price` | `DECIMAL(18,2)` | Giá |
| `Quantity` | `INT` | Số lượng |
| `Description` | `NVARCHAR(500)` | Mô tả |

## Giải thích các phần chính

### 1. Model Book

File:

```text
BUOI6/Models/Book.cs
```

Class `Book` đại diện cho bảng `Book` trong SQL Server. Các thuộc tính như `Title`, `Author`, `Price`, `Quantity`, `Description` tương ứng với các cột trong bảng.

### 2. DbContext

File:

```text
BUOI6/Data/BookManagementDbContext.cs
```

`BookManagementDbContext` là class trung gian để Entity Framework Core giao tiếp với SQL Server.

```csharp
public DbSet<Book> Books { get; set; }
```

Dòng này khai báo EF Core sẽ quản lý bảng `Book` thông qua `DbSet<Book>`.

### 3. Đăng ký kết nối trong Program.cs

File:

```text
BUOI6/Program.cs
```

```csharp
builder.Services.AddDbContext<BookManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BookManagementConnection")));
```

Đoạn code này đọc connection string từ `appsettings.json` và đăng ký `BookManagementDbContext` để các controller/repository có thể sử dụng.

### 4. Repository Pattern

Interface:

```text
BUOI6/Repositories/IBookRepository.cs
```

Class thực thi:

```text
BUOI6/Repositories/BookRepository.cs
```

`BookRepository` chứa các hàm CRUD:

| Hàm | Chức năng |
| --- | --- |
| `GetAllAsync` | Lấy danh sách sách, có tìm kiếm và sắp xếp |
| `GetByIdAsync` | Lấy 1 sách theo `Id` |
| `AddAsync` | Thêm sách |
| `UpdateAsync` | Cập nhật sách |
| `DeleteAsync` | Xóa sách |

Các thao tác này dùng ORM Entity Framework Core:

```csharp
_context.Books.Add(book);
_context.Books.Update(book);
_context.Books.Remove(book);
await _context.SaveChangesAsync();
```

### 5. Controller

File:

```text
BUOI6/Controllers/BookController.cs
```

`BookController` nhận request từ người dùng, gọi `IBookRepository`, sau đó trả dữ liệu ra View.

Ví dụ khi thêm sách:

1. Người dùng nhập form thêm sách.
2. Form gửi request `POST /Book/Create`.
3. `BookController.Create(Book book)` nhận dữ liệu.
4. Controller gọi `_bookRepository.AddAsync(book)`.
5. Repository dùng EF Core thêm dữ liệu vào SQL Server.

### 6. View

Thư mục:

```text
BUOI6/Views/Book
```

Các màn hình chính:

| File | Chức năng |
| --- | --- |
| `Index.cshtml` | Danh sách sách, tìm kiếm, sắp xếp |
| `Create.cshtml` | Thêm sách |
| `Edit.cshtml` | Sửa sách |
| `Delete.cshtml` | Xác nhận xóa |
| `Detail.cshtml` | Xem chi tiết |

## Các URL chính

| URL | Chức năng |
| --- | --- |
| `/Book` | Danh sách sách |
| `/Book/Create` | Thêm sách |
| `/Book/Edit/{id}` | Sửa sách |
| `/Book/Delete/{id}` | Xóa sách |
| `/Book/Detail/{id}` | Chi tiết sách |

## Kiểm tra bằng SQL Server

Có thể kiểm tra dữ liệu bằng SQL Server Management Studio hoặc `sqlcmd`:

```powershell
sqlcmd -S localhost -E -d BookManagement -Q "SELECT * FROM dbo.Book"
```

Nếu thấy danh sách sách hiển thị, nghĩa là project đã kết nối SQL Server thành công.
