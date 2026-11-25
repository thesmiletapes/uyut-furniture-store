namespace UyutFurnitureStore.Bedin.WPF.Models;

public sealed class OrderItemDetail
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
    public string SummaryLine => $"{ProductName} × {Quantity} ({LineTotal:N0} ₽)";
}

public sealed class OrderRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerLogin { get; set; } = string.Empty;
    public string Status { get; set; } = "Оформлен";
    public decimal TotalAmount { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<OrderItemDetail> Items { get; } = [];

    public string TotalDisplay => $"{TotalAmount:N0} ₽";
    public string CreatedAtDisplay => CreatedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
    public string ItemsSummary => string.Join("; ", Items.Select(i => i.SummaryLine));
}
