using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using _3123410084_LeTienDuc_BLAZOR.Data;
using _3123410084_LeTienDuc_BLAZOR.Models;
namespace _3123410084_LeTienDuc_BLAZOR.Services;
public class ShopService(IDbContextFactory<ApplicationDbContext> factory, AuthenticationStateProvider authentication)
{
    public static string FallbackImage(string category) => category switch
    {
        "Cảm biến" => "/images/sensor.svg",
        "Màn hình hiển thị" => "/images/display.svg",
        "Module ngoại vi" => "/images/module.svg",
        _ => "/images/component.svg"
    };
    public static string Money(decimal value) => value.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + " ₫";
    public async Task RequireAdmin()
    {
        if (!(await authentication.GetAuthenticationStateAsync()).User.IsInRole("Admin")) throw new UnauthorizedAccessException("Bạn không có quyền quản trị.");
    }
    public async Task<int> PlaceOrder(Order order, IEnumerable<CartItem> items)
    {
        var cart = items.ToList();
        if (cart.Count == 0 || cart.Any(x => x.Quantity < 1)) throw new InvalidOperationException("Giỏ hàng không hợp lệ.");
        if (order.PaymentMethod is not ("COD" or "BankTransfer")) throw new InvalidOperationException("Phương thức thanh toán không hợp lệ.");
        await using var db = await factory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        order.Id = 0;
        order.UserId = (await authentication.GetAuthenticationStateAsync()).User.FindFirstValue(ClaimTypes.NameIdentifier);
        order.CreatedAt = DateTime.UtcNow;
        order.Status = order.PaymentMethod == "COD" ? "Chờ xử lý (COD)" : "Chờ chuyển khoản";
        order.OrderItems = [];
        foreach (var item in cart)
        {
            var product = await db.Products.FindAsync(item.ProductId);
            if (product == null || product.Stock < item.Quantity) throw new InvalidOperationException($"Sản phẩm {item.ProductName} không đủ tồn kho.");
            var changed = await db.Products.Where(p => p.Id == product.Id && p.Stock >= item.Quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - item.Quantity));
            if (changed != 1) throw new InvalidOperationException("Tồn kho vừa thay đổi. Vui lòng thử lại.");
            order.OrderItems.Add(new OrderItem { ProductId = product.Id, ProductName = product.Name, Quantity = item.Quantity, UnitPrice = product.Price, TotalPrice = product.Price * item.Quantity });
        }
        order.TotalAmount = order.OrderItems.Sum(x => x.TotalPrice);
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return order.Id;
    }
}

