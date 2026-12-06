using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace OnlineStore
{
    // All SQL used by the Products tab. The UI never contains SQL.
    public static class ProductData
    {
        public static DataTable Search(string text)
        {
            const string sql = @"
SELECT p.ProductID, p.SKU, p.ProductName, c.CategoryName, s.CompanyName AS Supplier,
       p.UnitPrice, p.StockQty, p.ReorderLevel, p.IsActive
FROM Product p
JOIN Category c ON c.CategoryID = p.CategoryID
JOIN Supplier s ON s.SupplierID = p.SupplierID
WHERE p.ProductName  LIKE @search
   OR p.SKU          LIKE @search
   OR c.CategoryName LIKE @search
   OR s.CompanyName  LIKE @search
ORDER BY p.ProductName;";

            return Db.Query(sql, new SqlParameter("@search", "%" + EscapeLike(text.Trim()) + "%"));
        }

        // Treat %, _ and [ typed by the user as normal characters.
        private static string EscapeLike(string text) =>
            text.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");

        // Two changes in ONE transaction: increase stock + log the movement.
        public static void Restock(int productId, int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");

            Db.InTransaction((connection, transaction) =>
            {
                using (var update = new SqlCommand(
                    "UPDATE Product SET StockQty = StockQty + @qty WHERE ProductID = @id;",
                    connection, transaction))
                {
                    update.Parameters.AddWithValue("@qty", quantity);
                    update.Parameters.AddWithValue("@id", productId);
                    if (update.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Product not found.");
                }

                using (var log = new SqlCommand(
                    @"INSERT INTO StockMovement (ProductID, MovementType, QtyChange, MovementDate, Note)
                      VALUES (@id, 'Purchase', @qty, GETDATE(), @note);",
                    connection, transaction))
                {
                    log.Parameters.AddWithValue("@id", productId);
                    log.Parameters.AddWithValue("@qty", quantity);
                    log.Parameters.AddWithValue("@note", "Restock from application");
                    log.ExecuteNonQuery();
                }
            });
        }

        public static void UpdatePrice(int productId, decimal price)
        {
            if (price < 0) throw new ArgumentException("Price cannot be negative.");

            Db.InTransaction((connection, transaction) =>
            {
                using var command = new SqlCommand(
                    "UPDATE Product SET UnitPrice = @price WHERE ProductID = @id;",
                    connection, transaction);
                command.Parameters.AddWithValue("@price", price);
                command.Parameters.AddWithValue("@id", productId);
                if (command.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Product not found.");
            });
        }
    }
}
