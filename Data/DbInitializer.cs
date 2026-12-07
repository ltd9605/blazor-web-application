using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using _3123410084_LeTienDuc_BLAZOR.Models;

namespace _3123410084_LeTienDuc_BLAZOR.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Tự động tạo CSDL và bảng nếu chưa tồn tại trong MySQL
            await context.Database.EnsureCreatedAsync();

            // 1. Khởi tạo Role (Admin, Customer)
            string[] roles = { "Admin", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Khởi tạo tài khoản Quản trị viên (Admin)
            var adminEmail = "admin@shop.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Quản Trị Viên Hệ Thống (Blazor)",
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. Khởi tạo tài khoản Khách hàng (Customer)
            var customerEmail = "customer@shop.com";
            var customerUser = await userManager.FindByEmailAsync(customerEmail);
            if (customerUser == null)
            {
                customerUser = new ApplicationUser
                {
                    UserName = customerEmail,
                    Email = customerEmail,
                    FullName = "Lê Tiến Đức (Khách hàng)",
                    Address = "273 An Dương Vương, Phường 3, Quận 5, TP.HCM",
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(customerUser, "Customer@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(customerUser, "Customer");
                }
            }

            // 4. Khởi tạo 12 dòng sản phẩm mẫu
            if (!await context.Products.AnyAsync())
            {
                var sampleProducts = new List<Product>
                {
                    new Product
                    {
                        Name = "Mạch Vi điều khiển ESP32-WROOM-32D Dual-Core WiFi & Bluetooth",
                        Category = "Vi điều khiển",
                        Price = 85000,
                        Stock = 120,
                        Description = "ESP32-WROOM-32D tích hợp vi xử lý 2 nhân 32-bit Xtensa LX6, hỗ trợ kết nối Wi-Fi 802.11 b/g/n và Bluetooth 4.2 BR/EDR & BLE. Phù hợp tuyệt vời cho các dự án IoT thông minh.",
                        ImageUrl = "https://images.unsplash.com/photo-1518770660439-4636190af475?w=500"
                    },
                    new Product
                    {
                        Name = "Bo mạch Arduino Uno R3 (Chip dán Atmega328P kèm cáp nạp)",
                        Category = "Vi điều khiển",
                        Price = 125000,
                        Stock = 50,
                        Description = "Bo mạch lập trình Arduino Uno R3 kinh điển dành cho học sinh, sinh viên và kỹ sư mới bắt đầu tiếp cận thế giới nhúng và tự động hóa.",
                        ImageUrl = "https://images.unsplash.com/photo-1553406830-ef2513450d76?w=500"
                    },
                    new Product
                    {
                        Name = "Mạch vi điều khiển STM32F103C8T6 ARM Cortex-M3 (Blue Pill)",
                        Category = "Vi điều khiển",
                        Price = 65000,
                        Stock = 85,
                        Description = "Mạch vi điều khiển nền tảng ARM Cortex-M3 tốc độ 72MHz mạnh mẽ, 64KB Flash, 20KB SRAM, hỗ trợ gỡ lỗi ST-Link và nạp qua UART/SWD.",
                        ImageUrl = "https://images.unsplash.com/photo-1591488320449-011701bb6704?w=500"
                    },
                    new Product
                    {
                        Name = "Bo mạch Raspberry Pi Pico RP2040 Dual-Core ARM Cortex-M0+",
                        Category = "Vi điều khiển",
                        Price = 110000,
                        Stock = 60,
                        Description = "Mạch vi điều khiển chính hãng từ Raspberry Pi Foundation, trang bị chip silicon RP2040, hỗ trợ lập trình C/C++ và MicroPython linh hoạt.",
                        ImageUrl = "https://images.unsplash.com/photo-1550751827-4bd374c3f58b?w=500"
                    },
                    new Product
                    {
                        Name = "Cảm biến nhiệt độ và độ ẩm kỹ thuật số DHT11",
                        Category = "Cảm biến",
                        Price = 25000,
                        Stock = 200,
                        Description = "Cảm biến DHT11 đo nhiệt độ (0-50°C) và độ ẩm (20-90% RH) với giao tiếp 1 dây (Single-bus) đơn giản, giá thành rẻ và độ tin cậy cao.",
                        ImageUrl = "https://images.unsplash.com/photo-1581092160607-ee22621dd758?w=500"
                    },
                    new Product
                    {
                        Name = "Cảm biến khoảng cách siêu âm HC-SR04 (Độ chính xác cao)",
                        Category = "Cảm biến",
                        Price = 32000,
                        Stock = 150,
                        Description = "Module cảm biến siêu âm phát hiện vật cản và đo cự ly từ 2cm đến 400cm với độ chính xác đạt tới 3mm. Dành cho xe tự hành, robot tránh vật cản.",
                        ImageUrl = "https://images.unsplash.com/photo-1581092335397-9583fe92d232?w=500"
                    },
                    new Product
                    {
                        Name = "Cảm biến chuyển động thân nhiệt hồng ngoại PIR HC-SR501",
                        Category = "Cảm biến",
                        Price = 28000,
                        Stock = 90,
                        Description = "Cảm biến chuyển động thụ động PIR phát hiện bức xạ hồng ngoại tỏa ra từ cơ thể người/động vật, ứng dụng cho hệ thống đèn tự động và báo động chống trộm.",
                        ImageUrl = "https://images.unsplash.com/photo-1558346490-a72e53ae2d4f?w=500"
                    },
                    new Product
                    {
                        Name = "Module Relay 4 Kênh 5V cách ly quang Opto (Optocoupler)",
                        Category = "Module ngoại vi",
                        Price = 48000,
                        Stock = 75,
                        Description = "Mạch đóng ngắt relay 4 kênh hỗ trợ điện áp tải AC 250V/10A hoặc DC 30V/10A, trang bị opto cách ly an toàn tuyệt đối cho vi điều khiển điều khiển thiết bị điện gia dụng.",
                        ImageUrl = "https://images.unsplash.com/photo-1563770660941-20978e870e26?w=500"
                    },
                    new Product
                    {
                        Name = "Bộ Module đọc thẻ từ RFID-RC522 13.56MHz kèm thẻ và móc khóa",
                        Category = "Module ngoại vi",
                        Price = 38000,
                        Stock = 110,
                        Description = "Module RFID RC522 sử dụng tần số 13.56MHz chuẩn SPI, thích hợp cho hệ thống điểm danh, khóa cửa thông minh, kiểm soát ra vào cửa từ.",
                        ImageUrl = "https://images.unsplash.com/photo-1563986768609-322da13575f3?w=500"
                    },
                    new Product
                    {
                        Name = "Module truyền thông không dây Bluetooth HC-05 Master/Slave",
                        Category = "Module ngoại vi",
                        Price = 75000,
                        Stock = 65,
                        Description = "Module Bluetooth HC-05 cho phép giao tiếp UART không dây giữa vi điều khiển với điện thoại Android, máy tính một cách ổn định và dễ dàng lập trình.",
                        ImageUrl = "https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=500"
                    },
                    new Product
                    {
                        Name = "Màn hình OLED 0.96 inch giao tiếp I2C 128x64 (Xanh dương)",
                        Category = "Màn hình hiển thị",
                        Price = 65000,
                        Stock = 80,
                        Description = "Màn hình OLED độ tương phản cao, góc nhìn rộng, tiêu thụ điện năng cực thấp, chỉ cần 2 chân SDA và SCL để giao tiếp với mọi loại vi điều khiển.",
                        ImageUrl = "https://images.unsplash.com/photo-1517420704952-d9f39e95b43e?w=500"
                    },
                    new Product
                    {
                        Name = "Màn hình LCD 1602 kèm mạch chuyển đổi I2C hàn sẵn",
                        Category = "Màn hình hiển thị",
                        Price = 55000,
                        Stock = 95,
                        Description = "Màn hình hiển thị ký tự 16 cột x 2 dòng có đèn nền xanh lam rực rỡ, kèm board PCF8574 giúp tiết kiệm tối đa chân IO trên mạch lập trình.",
                        ImageUrl = "https://images.unsplash.com/photo-1518770660439-4636190af475?w=500"
                    }
                };

                await context.Products.AddRangeAsync(sampleProducts);
                await context.SaveChangesAsync();
            }

            // 5. Khởi tạo hóa đơn mẫu
            if (!await context.Orders.AnyAsync())
            {
                var p1 = await context.Products.OrderBy(p => p.Id).FirstOrDefaultAsync();
                if (p1 != null)
                {
                    var sampleOrder = new Order
                    {
                        UserId = customerUser?.Id,
                        CustomerName = "Lê Tiến Đức",
                        Email = "customer@shop.com",
                        PhoneNumber = "0901234567",
                        ShippingAddress = "273 An Dương Vương, P.3, Q.5, TP.HCM",
                        Note = "Đơn hàng mẫu khởi tạo từ hệ thống Blazor",
                        PaymentMethod = "COD",
                        Status = "Đang giao",
                        CreatedAt = DateTime.UtcNow.AddHours(-3),
                        TotalAmount = p1.Price * 2,
                        OrderItems = new List<OrderItem>
                        {
                            new OrderItem
                            {
                                ProductId = p1.Id,
                                ProductName = p1.Name,
                                UnitPrice = p1.Price,
                                Quantity = 2,
                                TotalPrice = p1.Price * 2
                            }
                        }
                    };

                    p1.Stock = Math.Max(0, p1.Stock - 2);
                    await context.Orders.AddAsync(sampleOrder);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}



