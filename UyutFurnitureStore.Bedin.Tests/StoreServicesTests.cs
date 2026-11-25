using UyutFurnitureStore.Bedin.WPF.Data;
using UyutFurnitureStore.Bedin.WPF.Helpers;
using UyutFurnitureStore.Bedin.WPF.Models;
using UyutFurnitureStore.Bedin.WPF.Services;
using Xunit;

namespace UyutFurnitureStore.Bedin.Tests;

public sealed class StoreServicesTests
{
    private readonly AuthService _auth = new();
    private readonly CategoryService _categories = new();
    private readonly ProductService _products = new();
    private readonly OrderService _orders = new();

    [Fact]
    public void Auth_ValidatesCredentialsAndRejectsBadPassword()
    {
        var admin = _auth.Authenticate("admin", "admin123");
        var kedin = _auth.Authenticate("kedin", "kedin123");
        var wrong = _auth.Authenticate("admin", "wrong_pass");

        Assert.NotNull(admin);
        Assert.True(admin!.IsAdmin);
        Assert.NotNull(kedin);
        Assert.False(kedin!.IsAdmin);
        Assert.Null(wrong);
    }

    [Fact]
    public void Catalog_And_StarterCart_HaveSeededData()
    {
        var cats = _categories.GetAll();
        var all = _products.GetAll();
        var compactSofas = _products.GetFiltered(null, cats[0].Id, 180, 100, 40000m, true);

        Assert.True(cats.Count >= 4);
        Assert.True(all.Count >= 24);
        Assert.NotEmpty(compactSofas);
        Assert.All(compactSofas, p =>
        {
            Assert.True(p.WidthCm <= 180);
            Assert.True(p.DepthCm <= 100);
            Assert.True(p.Price <= 40000m);
        });

        var admin = _auth.Authenticate("admin", "admin123")!;
        var kedin = _auth.Authenticate("kedin", "kedin123")!;
        var smirnova = _auth.Authenticate("smirnova", "client123")!;
        Assert.True(_orders.GetByUser(admin.Id).Count >= 3);
        Assert.True(_orders.GetByUser(kedin.Id).Count >= 3);
        Assert.True(_orders.GetByUser(smirnova.Id).Count >= 3);

        AppSession.ClearCart();
        AppSession.SeedStarterCartIfEmpty();
        Assert.True(AppSession.CartCount >= 2);
        AppSession.ClearCart();
    }

    [Fact]
    public void ProductCrud_And_OrderTransaction_WorkEndToEnd()
    {
        var catId = _categories.GetAll()[0].Id;
        var kedin = _auth.Authenticate("kedin", "kedin123")!;
        var createdProductId = 0;
        var createdOrderId = 0;

        try
        {
            createdProductId = _products.Save(new Product
            {
                CategoryId = catId,
                Name = "Тестовый диван Проверка",
                Material = "Велюр",
                WidthCm = 150,
                DepthCm = 80,
                HeightCm = 75,
                Price = 25000m,
                StockQty = 5,
                ImagePath = "Assets/Images/sofa_skandi.jpg",
                Description = "Временная тестовая позиция"
            });

            var loaded = _products.GetById(createdProductId);
            Assert.NotNull(loaded);
            Assert.Equal("Тестовый диван Проверка", loaded!.Name);

            createdOrderId = _orders.CreateOrder(
                kedin.Id,
                "г. Москва, Тестовая ул., д. 1",
                "Автотест",
                [new CartItem(loaded, 2)]);

            var history = _orders.GetByUser(kedin.Id);
            Assert.Contains(history, o => o.Id == createdOrderId && o.Items.Any(i => i.ProductId == createdProductId));

            // Проверка защиты от удаления товара, участвующего в заказе
            Assert.Throws<InvalidOperationException>(() => _products.Delete(createdProductId));
        }
        finally
        {
            if (createdOrderId > 0)
                Db.Execute("DELETE FROM orders WHERE id = @id;", ("@id", createdOrderId));
            if (createdProductId > 0)
                Db.Execute("DELETE FROM products WHERE id = @id;", ("@id", createdProductId));
        }
    }
}
