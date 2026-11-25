namespace UyutFurnitureStore.Bedin.WPF.Models;

public sealed class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public int WidthCm { get; set; }
    public int DepthCm { get; set; }
    public int HeightCm { get; set; }
    public decimal Price { get; set; }
    public int StockQty { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public string DimensionsDisplay => $"{WidthCm} × {DepthCm} × {HeightCm} см";
    public string PriceDisplay => $"{Price:N0} ₽";
    public bool IsInStock => StockQty > 0;
    public string StockDisplay => StockQty > 0 ? $"В наличии: {StockQty} шт." : "Под заказ";
}
