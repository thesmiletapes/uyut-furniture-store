using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UyutFurnitureStore.Bedin.WPF.Helpers;

/// <summary>
/// Загрузка изображений и логотипа с безопасным fallback-плейсхолдером.
/// </summary>
public static class ImageHelper
{
    private static readonly Dictionary<string, ImageSource> PlaceholderCache = new(StringComparer.OrdinalIgnoreCase);

    public static ImageSource LoadProductImage(string? relativePath, string? fallbackLabel = null)
    {
        var resolved = ResolveAssetPath(relativePath);
        if (resolved is not null)
        {
            var bmp = TryLoadBitmap(resolved);
            if (bmp is not null) return bmp;
        }

        var label = string.IsNullOrWhiteSpace(fallbackLabel) ? "УЮТ" : fallbackLabel;
        return GetOrCreatePlaceholder(label);
    }

    public static ImageSource? LoadLogoPng()
    {
        var resolved = ResolveAssetPath("Assets/Images/logo.png") ?? ResolveAssetPath("Assets/logo.png");
        return resolved is null ? null : TryLoadBitmap(resolved);
    }

    public static ImageSource? TryLoadWindowIcon()
    {
        var ico = ResolveAssetPath("Assets/logo.ico") ?? ResolveAssetPath("Assets/Images/logo.ico");
        if (ico is not null && File.Exists(ico))
        {
            return BitmapFrame.Create(
                new Uri(ico, UriKind.Absolute),
                BitmapCreateOptions.PreservePixelFormat,
                BitmapCacheOption.OnLoad
            );
        }

        return LoadLogoPng();
    }

    public static string CopyImageToAssets(string sourceFilePath)
    {
        if (!File.Exists(sourceFilePath))
            throw new FileNotFoundException("Выбранный файл изображения не найден.", sourceFilePath);

        var ext = Path.GetExtension(sourceFilePath).ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png" or ".webp" or ".bmp"))
            throw new ArgumentException("Поддерживаются изображения формата JPG, PNG, BMP или WEBP.");

        var fileName = $"{Path.GetFileNameWithoutExtension(sourceFilePath)}_{DateTime.Now:yyyyMMddHHmmss}{ext}";
        var relative = $"Assets/Images/{fileName}";

        var runtimeImagesDir = Path.Combine(AppContext.BaseDirectory, "Assets", "Images");
        Directory.CreateDirectory(runtimeImagesDir);
        File.Copy(sourceFilePath, Path.Combine(runtimeImagesDir, fileName), overwrite: true);

        var projectDir = FindProjectRoot();
        if (projectDir is not null)
        {
            var sourceImagesDir = Path.Combine(projectDir, "Assets", "Images");
            Directory.CreateDirectory(sourceImagesDir);
            File.Copy(sourceFilePath, Path.Combine(sourceImagesDir, fileName), overwrite: true);
        }

        return relative;
    }

    private static BitmapImage? TryLoadBitmap(string fullPath)
    {
        try
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(fullPath, UriKind.Absolute);
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }
        catch
        {
            return null;
        }
    }

    private static string? ResolveAssetPath(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return null;

        if (Path.IsPathRooted(relativePath) && File.Exists(relativePath))
            return relativePath;

        var normalized = relativePath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
        var runtimeCandidate = Path.Combine(AppContext.BaseDirectory, normalized);
        if (File.Exists(runtimeCandidate))
            return runtimeCandidate;

        var projectDir = FindProjectRoot();
        if (projectDir is not null)
        {
            var projectCandidate = Path.Combine(projectDir, normalized);
            if (File.Exists(projectCandidate))
                return projectCandidate;
        }

        return null;
    }

    private static string? FindProjectRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 6 && dir is not null; i++, dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "UyutFurnitureStore.Bedin.WPF.csproj")))
                return dir.FullName;
        }
        return null;
    }

    private static ImageSource GetOrCreatePlaceholder(string label)
    {
        if (PlaceholderCache.TryGetValue(label, out var cached))
            return cached;

        var group = new DrawingGroup();
        var bgBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAF3FC"));
        var accentBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BEDAF4"));
        var inkBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#144E88"));

        group.Children.Add(new GeometryDrawing(bgBrush, null, new RectangleGeometry(new Rect(0, 0, 320, 220))));
        group.Children.Add(new GeometryDrawing(accentBrush, null, new EllipseGeometry(new Point(160, 96), 46, 46)));

        // Простой контур дивана/мебели в центре плейсхолдера
        var iconPen = new Pen(inkBrush, 3) { LineJoin = PenLineJoin.Round, StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        var sofa = Geometry.Parse("M 118,104 L 118,86 Q 118,80 124,80 L 196,80 Q 202,80 202,86 L 202,104 M 112,96 L 118,96 L 118,116 L 202,116 L 202,96 L 208,96 L 208,118 L 112,118 Z M 122,118 L 122,126 M 198,118 L 198,126");
        group.Children.Add(new GeometryDrawing(null, iconPen, sofa));

        var formatted = new FormattedText(
            label.Length > 20 ? label[..20] : label,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface("Segoe UI"),
            13,
            inkBrush,
            1.25);
        var textGeom = formatted.BuildGeometry(new Point((320 - formatted.Width) / 2, 152));
        group.Children.Add(new GeometryDrawing(inkBrush, null, textGeom));

        var drawing = new DrawingImage(group);
        drawing.Freeze();
        PlaceholderCache[label] = drawing;
        return drawing;
    }
}
