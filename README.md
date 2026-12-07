# Ductech — Blazor Server

Website bán linh kiện điện tử của **Lê Tiến Đức — 3123410084**.

## Chạy ứng dụng

Yêu cầu: .NET SDK 10 và MySQL 8 đang chạy.

1. Sửa connection string trong `appsettings.json` theo MySQL của máy.
2. Từ thư mục chứa ba dự án, chạy:

```powershell
dotnet run --project .\3123410084_LeTienDuc_BLAZOR --launch-profile http
```

Mở **http://localhost:5096**.

Ứng dụng dùng Interactive Server; cần giữ kết nối tới server khi thao tác giỏ hàng và quản trị.

## Dùng chung database với Razor/MVC

Mặc định cả ba dự án kết nối tới database **ecommerce**, với schema tương thích:
Products, Orders, OrderItems và các bảng AspNet* của Identity.

Dữ liệu sản phẩm, tài khoản và đơn hàng dùng chung. Cookie đăng nhập và giỏ hàng thuộc riêng từng website. Không cần chạy Razor/MVC để sử dụng Blazor.

## Chạy với database độc lập

Đổi `Database=ecommerce` thành `Database=ecommerce_blazor` trong connection string, hoặc dùng biến môi trường:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Port=3306;Database=ecommerce_blazor;User=root;Password=;"
dotnet run --project .\3123410084_LeTienDuc_BLAZOR --launch-profile http
```

Vẫn cần MySQL; không yêu cầu SQLite hay chạy một dự án khác. Tài khoản MySQL cần có quyền tạo database/bảng.

`Data/DbInitializer.cs` tự tạo database, role Admin/Customer, tài khoản mẫu, 12 sản phẩm và một đơn hàng mẫu. Chỉ thêm sản phẩm/đơn mẫu khi bảng tương ứng trống; không xóa hay ghi đè dữ liệu đang có.

| Vai trò | Email | Mật khẩu |
| --- | --- | --- |
| Quản trị | admin@shop.com | Admin@123 |
| Khách hàng | customer@shop.com | Customer@123 |

Nếu tài khoản đã tồn tại trong database dùng chung, mật khẩu hiện có được giữ nguyên.

## Chức năng

- Danh mục, tìm kiếm tức thời, lọc, sắp xếp và phân trang sản phẩm.
- Chi tiết sản phẩm, sản phẩm liên quan, hiển thị tồn kho.
- Giỏ hàng lưu localStorage theo trình duyệt; sửa số lượng, xóa từng dòng hoặc toàn bộ.
- Đăng ký, đăng nhập Identity, ghi nhớ đăng nhập và đăng xuất bằng POST có antiforgery.
- Khách vãng lai hoặc thành viên đều có thể đặt hàng với COD/chuyển khoản.
- Giá được đọc lại từ database; trừ kho có điều kiện và ghi đơn trong một transaction.
- Thành viên xem đơn hàng thuộc tài khoản của mình.
- Quản trị: thống kê, thêm/sửa/xóa sản phẩm, xem/lọc đơn và cập nhật trạng thái, xem danh sách tài khoản và vai trò.
- Hủy đơn hoàn kho đúng một lần; đơn đã hủy không mở lại. Sản phẩm đã có đơn hàng không bị xóa.
- Giao diện responsive xanh ngọc, hình minh họa dự phòng cục bộ khi ảnh sản phẩm không tải được.

Chuyển khoản chỉ tạo đơn chờ xác nhận, không kết nối cổng thanh toán hay tự xác nhận đã nhận tiền.

## Cấu trúc

- `Components/Pages`: các trang Blazor và biểu mẫu tài khoản.
- `Components/Layout`: bố cục chung.
- `Data/ApplicationDbContext.cs`: schema EF Core giống Razor/MVC.
- `Data/DbInitializer.cs`: khởi tạo và dữ liệu mẫu.
- `Services/CartService.cs`: giỏ hàng.
- `Services/ShopService.cs`: đặt hàng và kiểm tra quyền quản trị.
- `wwwroot/app.css`: giao diện responsive.

Chế độ Development lưu khóa bảo vệ cookie trong `App_Data/keys`, được loại khỏi git. Production dùng cấu hình Data Protection mặc định của ASP.NET Core.

## Kiểm tra

```powershell
dotnet build .\3123410084_LeTienDuc_BLAZOR
```

Đã kiểm tra bằng trình duyệt với MySQL tách riêng: danh sách sản phẩm, tìm kiếm tương tác, giỏ hàng qua lần tải trang, đặt hàng khách vãng lai, chặn truy cập quản trị khi chưa đăng nhập, đăng nhập quản trị và dashboard.

