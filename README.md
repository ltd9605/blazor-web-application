# Ductech - Blazor Web Application

Website bán linh kiện điện tử **Ductech**, được xây dựng bằng ASP.NET Core Blazor và MySQL.


## Công nghệ và cấu trúc dự án

- **Framework:** .NET 10 / ASP.NET Core
- **UI:** Blazor Server, Interactive Server Components
- **Cơ sở dữ liệu:** MySQL 8
- **ORM:** Entity Framework Core 9
- **Xác thực:** ASP.NET Core Identity
- **Tên project file:** `blazor-web-application.csproj`
- **Namespace gốc trong mã nguồn:** `BlazorWebApplication`

## Yêu cầu

- .NET SDK 10
- MySQL Server 8 trở lên
- Trình duyệt hiện đại

## Cài đặt và chạy ứng dụng

Từ thư mục gốc của repository:

```bash
dotnet restore blazor-web-application.csproj
dotnet run --project blazor-web-application.csproj --launch-profile http
```

Ứng dụng mặc định chạy tại:

- http://localhost:5096

HTTPS profile có cấu hình tại:

- https://localhost:7266
- http://localhost:5096

## Cấu hình MySQL

Connection string mặc định trong `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=ecommerce;User=root;Password=;"
  }
}
```

Hãy thay thông tin `Server`, `Port`, `User` và `Password` cho phù hợp với máy đang chạy. Tài khoản MySQL cần quyền tạo database và bảng.

Để dùng database riêng thay vì database `ecommerce`, có thể sửa `Database` trong connection string hoặc thiết lập biến môi trường:

```bash
export ConnectionStrings__DefaultConnection='Server=localhost;Port=3306;Database=ecommerce_blazor;User=root;Password=;'
dotnet run --project blazor-web-application.csproj --launch-profile http
```

Trong PowerShell:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Port=3306;Database=ecommerce_blazor;User=root;Password=;"
dotnet run --project blazor-web-application.csproj --launch-profile http
```

Khởi động ứng dụng lần đầu tự tạo database/bảng bằng `EnsureCreatedAsync()`. `Data/DbInitializer.cs` cũng tự tạo:

- Role `Admin` và `Customer`
- Tài khoản quản trị và tài khoản khách hàng mẫu
- 12 sản phẩm linh kiện điện tử
- Một đơn hàng mẫu

Các dữ liệu mẫu chỉ được thêm khi bảng tương ứng đang trống; dữ liệu hiện có không bị ghi đè hoặc xóa.

## Tài khoản mẫu

| Vai trò | Email | Mật khẩu |
| --- | --- | --- |
| Quản trị | `admin@shop.com` | `Admin@123` |
| Khách hàng | `customer@shop.com` | `Customer@123` |

Nếu tài khoản đã tồn tại trong database, mật khẩu hiện có sẽ được giữ nguyên.

## Chức năng

### Cửa hàng

- Trang chủ thương hiệu Ductech
- Danh mục sản phẩm theo `Vi điều khiển`, `Cảm biến`, `Module ngoại vi` và `Màn hình hiển thị`
- Tìm kiếm theo tên/mô tả
- Lọc theo danh mục
- Sắp xếp theo mới nhất, giá hoặc tên
- Phân trang và xem chi tiết sản phẩm
- Hiển thị trạng thái còn/hết hàng
- Sử dụng ảnh minh họa dự phòng trong `wwwroot/images/` khi ảnh sản phẩm không tải được

### Giỏ hàng và đặt hàng

- Giỏ hàng lưu trong `localStorage` của trình duyệt với khóa `ducshop.cart`
- Thêm, sửa số lượng, xóa từng dòng và xóa toàn bộ giỏ hàng
- Tự tải lại giỏ hàng sau khi điều hướng/khởi tạo trang
- Đăng nhập hoặc đặt hàng với tư cách khách vãng lai
- Hỗ trợ thanh toán COD hoặc chuyển khoản
- Đơn chuyển khoản ở trạng thái chờ xác nhận, không tự xác nhận đã nhận tiền
- Giá và tồn kho được kiểm tra lại trước khi tạo đơn
- Giảm tồn kho và ghi đơn trong transaction có mức cô lập `Serializable`

### Tài khoản

- Đăng ký tài khoản
- Đăng nhập và ghi nhớ đăng nhập
- Đăng xuất bằng POST có antiforgery
- Xem đơn hàng của tài khoản đang đăng nhập
- Trang truy cập bị từ chối cho tài khoản không có quyền

### Trang quản trị

- Dashboard thống kê
- Thêm, sửa và xóa sản phẩm
- Xem danh sách, lọc và cập nhật trạng thái đơn hàng
- Xem danh sách tài khoản và vai trò
- Kiểm tra quyền `Admin` ở cả giao diện và service

## Các route chính

| Route | Chức năng |
| --- | --- |
| `/` | Trang chủ và danh mục sản phẩm |
| `/product/{Id}` | Chi tiết sản phẩm |
| `/cart` | Giỏ hàng |
| `/checkout` | Thông tin và xác nhận đặt hàng |
| `/order-confirmation/{Id}` | Xác nhận đơn hàng |
| `/orders` | Đơn hàng của tài khoản |
| `/account/login` | Đăng nhập |
| `/account/register` | Đăng ký |
| `/account/logout` | Đăng xuất |
| `/account/denied` | Truy cập bị từ chối |
| `/admin` | Dashboard quản trị |
| `/admin/products` | Quản lý sản phẩm |
| `/admin/products/create` | Thêm sản phẩm |
| `/admin/products/edit/{Id}` | Sửa sản phẩm |
| `/admin/orders` | Quản lý đơn hàng |
| `/admin/users` | Danh sách tài khoản |

## Cấu trúc thư mục

- `Components/Pages/`: các trang Blazor
- `Components/Layout/`: header, footer, navigation và layout dùng chung
- `Components/Pages/Admin*.razor`: giao diện quản trị
- `Data/ApplicationDbContext.cs`: DbContext và ánh xạ dữ liệu Identity
- `Data/DbInitializer.cs`: tạo tài khoản, dữ liệu mẫu và khởi tạo database
- `Models/`: entity và view model
- `Services/CartService.cs`: trạng thái và thao tác giỏ hàng
- `Services/ShopService.cs`: đặt hàng, tính tiền và kiểm tra quyền quản trị
- `wwwroot/app.css`: giao diện responsive
- `wwwroot/images/`: ảnh fallback cho các loại sản phẩm
- `App_Data/keys/`: khóa Data Protection khi chạy môi trường Development
- `Properties/launchSettings.json`: profile HTTP/HTTPS và cổng mặc định

## Build và kiểm tra

Build project:

```bash
dotnet build blazor-web-application.csproj
```

Chạy project:

```bash
dotnet run --project blazor-web-application.csproj --launch-profile http
```

## Ghi chú

- Development lưu khóa Data Protection trong `App_Data/keys`.
- Khi chạy Production, ứng dụng sử dụng cơ chế Data Protection mặc định của ASP.NET Core.
- Cookie đăng nhập được đặt tên `DucShop.Blazor`.
- Dữ liệu Identity được lưu trong MySQL nên tài khoản và đơn hàng có thể dùng chung nếu trỏ cùng database.
