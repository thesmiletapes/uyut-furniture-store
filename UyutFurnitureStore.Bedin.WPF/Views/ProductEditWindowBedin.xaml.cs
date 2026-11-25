using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using UyutFurnitureStore.Bedin.WPF.Helpers;
using UyutFurnitureStore.Bedin.WPF.Models;

namespace UyutFurnitureStore.Bedin.WPF.Views;

public partial class ProductEditWindowBedin : Window
{
    private readonly int _editingId;

    public ProductEditWindowBedin(Product? existing = null)
    {
        InitializeComponent();
        UiHelper.ApplyWindowDefaults(this);
        UiHelper.AttachDigitsOnly(WidthBox, DepthBox, HeightBox, StockBox);

        var categories = AppSession.CategoryService.GetAll();
        CategoryBox.ItemsSource = categories;

        if (existing is null)
        {
            HeadingText.Text = "Добавление товара";
            Title = "Добавление товара - Магазин мебели «Уют»";
            if (categories.Count > 0) CategoryBox.SelectedIndex = 0;
            StockBox.Text = "5";
            UpdatePreview();
            return;
        }

        _editingId = existing.Id;
        HeadingText.Text = $"Редактирование: {existing.Name}";
        Title = "Редактирование товара - Магазин мебели «Уют»";

        NameBox.Text = existing.Name;
        CategoryBox.SelectedValuePath = nameof(Category.Id);
        CategoryBox.SelectedValue = existing.CategoryId;
        MaterialBox.Text = existing.Material;
        WidthBox.Text = existing.WidthCm.ToString();
        DepthBox.Text = existing.DepthCm.ToString();
        HeightBox.Text = existing.HeightCm.ToString();
        PriceBox.Text = existing.Price.ToString("0.##", CultureInfo.InvariantCulture);
        StockBox.Text = existing.StockQty.ToString();
        DescriptionBox.Text = existing.Description;
        ImagePathBox.Text = existing.ImagePath;
        UpdatePreview();
    }

    private void UpdatePreview()
        => PreviewImage.Source = ImageHelper.LoadProductImage(ImagePathBox.Text, "Фото товара");

    private void OnImagePathChanged(object sender, TextChangedEventArgs e) => UpdatePreview();

    private void OnChoosePhotoClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выберите изображение мебели",
            Filter = "Изображения|*.jpg;*.jpeg;*.png;*.webp;*.bmp"
        };

        if (dialog.ShowDialog() != true) return;

        UiHelper.RunSafely(() =>
        {
            ImagePathBox.Text = ImageHelper.CopyImageToAssets(dialog.FileName);
            UpdatePreview();
        }, "Ошибка загрузки изображения");
    }

    private void OnSaveClick(object sender, RoutedEventArgs e)
    {
        if (CategoryBox.SelectedItem is not Category cat)
        {
            UiHelper.ShowWarning("Выберите категорию.");
            return;
        }

        if (!int.TryParse(WidthBox.Text.Trim(), out var width) ||
            !int.TryParse(DepthBox.Text.Trim(), out var depth) ||
            !int.TryParse(HeightBox.Text.Trim(), out var height) ||
            !int.TryParse(StockBox.Text.Trim(), out var stock) ||
            !decimal.TryParse(PriceBox.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
        {
            UiHelper.ShowWarning("Проверьте числовые поля: габариты, цену и остаток.");
            return;
        }

        UiHelper.RunSafely(() =>
        {
            var product = new Product
            {
                Id = _editingId,
                CategoryId = cat.Id,
                Name = NameBox.Text,
                Material = MaterialBox.Text,
                WidthCm = width,
                DepthCm = depth,
                HeightCm = height,
                Price = price,
                StockQty = stock,
                ImagePath = ImagePathBox.Text,
                Description = DescriptionBox.Text
            };

            AppSession.ProductService.Save(product);
            UiHelper.ShowInfo("Товар сохранен.");
            DialogResult = true;
            Close();
        }, "Ошибка сохранения товара");
    }
}
