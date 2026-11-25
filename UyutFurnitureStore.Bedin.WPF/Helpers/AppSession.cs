using System.Collections.ObjectModel;
using UyutFurnitureStore.Bedin.WPF.Models;
using UyutFurnitureStore.Bedin.WPF.Services;

namespace UyutFurnitureStore.Bedin.WPF.Helpers;

/// <summary>
/// Состояние текущей сессии пользователя, корзина и общие экземпляры сервисов.
/// </summary>
public static class AppSession
{
    public static AuthService AuthService { get; } = new();
    public static CategoryService CategoryService { get; } = new();
    public static ProductService ProductService { get; } = new();
    public static OrderService OrderService { get; } = new();

    public static User? CurrentUser { get; set; }
    public static ObservableCollection<CartItem> Cart { get; } = [];

    public static int CartCount => Cart.Sum(i => i.Quantity);
    public static decimal CartTotal => Cart.Sum(i => i.LineTotal);
    public static string CartTotalDisplay => $"{CartTotal:N0} ₽";

    public static void AddToCart(Product product, int quantity = 1)
    {
        if (quantity <= 0) return;

        var existing = Cart.FirstOrDefault(i => i.Product.Id == product.Id);
        if (existing is not null)
        {
            existing.Quantity += quantity;
            return;
        }

        Cart.Add(new CartItem(product, quantity));
    }

    public static void SeedStarterCartIfEmpty()
    {
        if (Cart.Count > 0) return;

        var starterItems = ProductService.GetFiltered(null, null, null, null, null, true)
            .OrderBy(p => p.Id)
            .Take(2)
            .ToList();

        foreach (var item in starterItems)
            AddToCart(item, 1);
    }

    public static void ClearCart() => Cart.Clear();

    public static void SignOut()
    {
        CurrentUser = null;
        ClearCart();
    }
}
