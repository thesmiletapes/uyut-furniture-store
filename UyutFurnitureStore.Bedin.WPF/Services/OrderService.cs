using Npgsql;
using UyutFurnitureStore.Bedin.WPF.Data;
using UyutFurnitureStore.Bedin.WPF.Models;

namespace UyutFurnitureStore.Bedin.WPF.Services;

public sealed class OrderService
{
    public static readonly string[] AllowedStatuses = ["Оформлен", "В обработке", "Доставлен", "Отменен"];

    public int CreateOrder(int userId, string deliveryAddress, string comment, IReadOnlyList<CartItem> items)
    {
        if (items.Count == 0)
            throw new ArgumentException("Корзина пуста.");

        var cleanAddress = deliveryAddress.Trim();
        if (string.IsNullOrWhiteSpace(cleanAddress))
            throw new ArgumentException("Укажите адрес доставки.");

        var total = items.Sum(i => i.LineTotal);
        var createdOrderId = 0;

        Db.InTransaction((conn, tx) =>
        {
            const string insertOrderSql = """
                INSERT INTO orders (user_id, status, total_amount, delivery_address, comment)
                VALUES (@user_id, 'Оформлен', @total, @address, @comment)
                RETURNING id;
                """;

            using (var orderCmd = Db.CreateCommand(
                       conn, tx, insertOrderSql,
                       ("@user_id", userId),
                       ("@total", total),
                       ("@address", cleanAddress),
                       ("@comment", comment.Trim())))
            {
                createdOrderId = Convert.ToInt32(orderCmd.ExecuteScalar()!);
            }

            const string insertItemSql = """
                INSERT INTO order_items (order_id, product_id, quantity, unit_price)
                VALUES (@order_id, @product_id, @qty, @price);
                """;

            const string deductStockSql = """
                UPDATE products
                SET stock_qty = GREATEST(0, stock_qty - @qty)
                WHERE id = @product_id;
                """;

            foreach (var item in items)
            {
                using var itemCmd = Db.CreateCommand(
                    conn, tx, insertItemSql,
                    ("@order_id", createdOrderId),
                    ("@product_id", item.Product.Id),
                    ("@qty", item.Quantity),
                    ("@price", item.Product.Price));
                itemCmd.ExecuteNonQuery();

                using var stockCmd = Db.CreateCommand(
                    conn, tx, deductStockSql,
                    ("@qty", item.Quantity),
                    ("@product_id", item.Product.Id));
                stockCmd.ExecuteNonQuery();
            }
        });

        return createdOrderId;
    }

    public List<OrderRecord> GetByUser(int userId) => QueryOrders("WHERE o.user_id = @user_id", ("@user_id", userId));

    public List<OrderRecord> GetAllForAdmin() => QueryOrders(string.Empty);

    public void UpdateStatus(int orderId, string status)
    {
        if (!AllowedStatuses.Contains(status))
            throw new ArgumentException("Недопустимый статус заказа.");

        Db.Execute("UPDATE orders SET status = @status WHERE id = @id;", ("@status", status), ("@id", orderId));
    }

    private static List<OrderRecord> QueryOrders(string whereClause, params (string, object?)[] parameters)
    {
        var sql = $"""
            SELECT o.id, o.user_id, u.full_name, u.login, o.status,
                   o.total_amount, o.delivery_address, o.comment, o.created_at,
                   oi.product_id, p.name, oi.quantity, oi.unit_price
            FROM orders o
            JOIN users u ON u.id = o.user_id
            JOIN order_items oi ON oi.order_id = o.id
            JOIN products p ON p.id = oi.product_id
            {whereClause}
            ORDER BY o.created_at DESC, o.id DESC, oi.id ASC;
            """;

        var ordersById = new Dictionary<int, OrderRecord>();
        var ordered = new List<OrderRecord>();

        using var conn = Db.OpenConnection();
        using var cmd = Db.CreateCommand(conn, null, sql, parameters);
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            var orderId = r.GetInt32(0);
            if (!ordersById.TryGetValue(orderId, out var order))
            {
                order = new OrderRecord
                {
                    Id = orderId,
                    UserId = r.GetInt32(1),
                    CustomerName = r.GetString(2),
                    CustomerLogin = r.GetString(3),
                    Status = r.GetString(4),
                    TotalAmount = r.GetDecimal(5),
                    DeliveryAddress = r.GetString(6),
                    Comment = r.GetString(7),
                    CreatedAt = r.GetDateTime(8)
                };
                ordersById[orderId] = order;
                ordered.Add(order);
            }

            order.Items.Add(new OrderItemDetail
            {
                ProductId = r.GetInt32(9),
                ProductName = r.GetString(10),
                Quantity = r.GetInt32(11),
                UnitPrice = r.GetDecimal(12)
            });
        }

        return ordered;
    }
}
