using _3123410084_LeTienDuc_BLAZOR.Models;
using Microsoft.JSInterop;
using System.Text.Json;
namespace _3123410084_LeTienDuc_BLAZOR.Services;
public class CartService(IJSRuntime js)
{
    public List<CartItem> Items { get; private set; } = [];
    public event Action? Changed;
    public int Count => Items.Sum(x => x.Quantity);
    public decimal Total => Items.Sum(x => x.Total);
    public string Message { get; private set; } = "";
    private bool loaded;
    public async Task LoadAsync()
    {
        if (loaded) return;
        try { var json = await js.InvokeAsync<string?>("localStorage.getItem", "ducshop.cart"); Items = json == null ? [] : JsonSerializer.Deserialize<List<CartItem>>(json) ?? []; loaded = true; Changed?.Invoke(); }
        catch (InvalidOperationException) { }
    }
    public async Task SaveAsync() { await js.InvokeVoidAsync("localStorage.setItem", "ducshop.cart", JsonSerializer.Serialize(Items)); Changed?.Invoke(); }
    public async Task AddAsync(Product p, int quantity = 1)
    {
        await LoadAsync();
        var item = Items.FirstOrDefault(x => x.ProductId == p.Id);
        if (quantity < 1 || (item?.Quantity ?? 0) + quantity > p.Stock) { Message = "Số lượng vượt quá tồn kho."; Changed?.Invoke(); return; }
        if (item == null) Items.Add(new CartItem { ProductId = p.Id, ProductName = p.Name, Price = p.Price, Quantity = quantity, ImageUrl = p.ImageUrl, Category = p.Category });
        else item.Quantity += quantity;
        Message = $"Đã thêm {p.Name} vào giỏ hàng.";
        await SaveAsync();
    }
    public async Task ClearAsync() { Items.Clear(); await SaveAsync(); }
}
