using System.ComponentModel;

namespace UyutFurnitureStore.Bedin.WPF.Models;

public sealed class CartItem : INotifyPropertyChanged
{
    private int _quantity;

    public Product Product { get; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (_quantity == value) return;
            _quantity = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Quantity)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LineTotal)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LineTotalDisplay)));
        }
    }

    public decimal LineTotal => Product.Price * Quantity;
    public string LineTotalDisplay => $"{LineTotal:N0} ₽";

    public CartItem(Product product, int quantity = 1)
    {
        Product = product;
        _quantity = quantity;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
