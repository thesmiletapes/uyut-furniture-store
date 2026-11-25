using Npgsql;
using UyutFurnitureStore.Bedin.WPF.Data;
using UyutFurnitureStore.Bedin.WPF.Models;

namespace UyutFurnitureStore.Bedin.WPF.Services;

public sealed class ProductService
{
    private const string SelectBase = """
        SELECT p.id, p.category_id, c.name AS category_name,
               p.name, p.material, p.width_cm, p.depth_cm, p.height_cm,
               p.price, p.stock_qty, p.image_path, p.description, p.created_at
        FROM products p
        JOIN categories c ON c.id = p.category_id
        """;

    public List<Product> GetAll() => GetFiltered(null, null, null, null, null, false);

    public List<Product> GetFiltered(
        string? search,
        int? categoryId,
        int? maxWidthCm,
        int? maxDepthCm,
        decimal? maxPrice,
        bool onlyInStock)
    {
        var conditions = new List<string>();
        var parameters = new List<(string, object?)>();

        if (!string.IsNullOrWhiteSpace(search))
        {
            conditions.Add("(p.name ILIKE @search OR p.material ILIKE @search)");
            parameters.Add(("@search", $"%{search.Trim()}%"));
        }

        if (categoryId is > 0)
        {
            conditions.Add("p.category_id = @category_id");
            parameters.Add(("@category_id", categoryId.Value));
        }

        // ИЗЮМИНКА: Подбор мебели по габаритам комнаты и бюджету
        if (maxWidthCm is > 0)
        {
            conditions.Add("p.width_cm <= @max_w");
            parameters.Add(("@max_w", maxWidthCm.Value));
        }

        if (maxDepthCm is > 0)
        {
            conditions.Add("p.depth_cm <= @max_d");
            parameters.Add(("@max_d", maxDepthCm.Value));
        }

        if (maxPrice is > 0)
        {
            conditions.Add("p.price <= @max_price");
            parameters.Add(("@max_price", maxPrice.Value));
        }

        if (onlyInStock)
        {
            conditions.Add("p.stock_qty > 0");
        }

        var where = conditions.Count > 0 ? " WHERE " + string.Join(" AND ", conditions) : string.Empty;
        var sql = $"{SelectBase}{where} ORDER BY p.id DESC;";

        return Db.Query(sql, MapProduct, parameters.ToArray());
    }

    public Product? GetById(int id)
    {
        var sql = $"{SelectBase} WHERE p.id = @id;";
        return Db.QueryFirstOrDefault(sql, MapProduct, ("@id", id));
    }

    public int Save(Product product)
    {
        ValidateProduct(product);

        if (product.Id <= 0)
        {
            const string insertSql = """
                INSERT INTO products (category_id, name, material, width_cm, depth_cm, height_cm, price, stock_qty, image_path, description)
                VALUES (@category_id, @name, @material, @w, @d, @h, @price, @stock, @img, @desc)
                RETURNING id;
                """;
            return Db.Scalar<int>(insertSql, ProductParams(product));
        }

        const string updateSql = """
            UPDATE products
            SET category_id = @category_id,
                name = @name,
                material = @material,
                width_cm = @w,
                depth_cm = @d,
                height_cm = @h,
                price = @price,
                stock_qty = @stock,
                image_path = @img,
                description = @desc
            WHERE id = @id;
            """;
        var list = ProductParams(product).ToList();
        list.Add(("@id", product.Id));
        Db.Execute(updateSql, list.ToArray());
        return product.Id;
    }

    public void Delete(int id)
    {
        const string linkedSql = "SELECT COUNT(*) FROM order_items WHERE product_id = @id;";
        if (Db.Scalar<long>(linkedSql, ("@id", id)) > 0)
        {
            throw new InvalidOperationException(
                "Невозможно удалить товар: он уже включен в оформленные заказы. Вы можете обнулить его остаток.");
        }

        Db.Execute("DELETE FROM products WHERE id = @id;", ("@id", id));
    }

    private static void ValidateProduct(Product p)
    {
        if (p.CategoryId <= 0) throw new ArgumentException("Выберите категорию.");
        if (string.IsNullOrWhiteSpace(p.Name)) throw new ArgumentException("Введите название товара.");
        if (string.IsNullOrWhiteSpace(p.Material)) throw new ArgumentException("Укажите материал.");
        if (p.WidthCm <= 0 || p.DepthCm <= 0 || p.HeightCm <= 0)
            throw new ArgumentException("Габариты (Ш × Г × В) должны быть положительными числами.");
        if (p.Price <= 0) throw new ArgumentException("Цена должна быть больше нуля.");
        if (p.StockQty < 0) throw new ArgumentException("Остаток не может быть отрицательным.");
    }

    private static (string, object?)[] ProductParams(Product p) =>
    [
        ("@category_id", p.CategoryId),
        ("@name", p.Name.Trim()),
        ("@material", p.Material.Trim()),
        ("@w", p.WidthCm),
        ("@d", p.DepthCm),
        ("@h", p.HeightCm),
        ("@price", p.Price),
        ("@stock", p.StockQty),
        ("@img", p.ImagePath.Trim()),
        ("@desc", p.Description.Trim())
    ];

    private static Product MapProduct(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        CategoryId = r.GetInt32(1),
        CategoryName = r.GetString(2),
        Name = r.GetString(3),
        Material = r.GetString(4),
        WidthCm = r.GetInt32(5),
        DepthCm = r.GetInt32(6),
        HeightCm = r.GetInt32(7),
        Price = r.GetDecimal(8),
        StockQty = r.GetInt32(9),
        ImagePath = r.GetString(10),
        Description = r.GetString(11),
        CreatedAt = r.GetDateTime(12)
    };
}
