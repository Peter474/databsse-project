using System.Data;
using Microsoft.Data.SqlClient;

namespace OnlineStore
{
    // Simple SELECTs that fill the New Order and Orders screens.
    public static class ScreenData
    {
        public static DataTable Customers() => Db.Query(
            @"SELECT CustomerID, FirstName + ' ' + LastName AS FullName, City
              FROM Customer ORDER BY FullName;");

        public static DataTable Employees() => Db.Query(
            @"SELECT EmployeeID, FirstName + ' ' + LastName AS FullName
              FROM Employee ORDER BY FullName;");

        public static DataTable ActiveProducts() => Db.Query(
            @"SELECT ProductID, ProductName, UnitPrice, StockQty
              FROM Product WHERE IsActive = 1 ORDER BY ProductName;");

        public static DataTable Orders() => Db.Query(
            @"SELECT o.OrderID, c.FirstName + ' ' + c.LastName AS Customer,
                     e.FirstName + ' ' + e.LastName AS Employee,
                     o.OrderDate, o.Status, o.ShipCity, o.TotalAmount
              FROM Orders o
              JOIN Customer c ON c.CustomerID = o.CustomerID
              JOIN Employee e ON e.EmployeeID = o.EmployeeID
              ORDER BY o.OrderDate DESC, o.OrderID DESC;");

        public static DataTable OrderItems(int orderId) => Db.Query(
            @"SELECT p.ProductName, i.Quantity, i.UnitPrice, i.Discount,
                     CAST(i.Quantity * i.UnitPrice * (1 - i.Discount) AS DECIMAL(12,2)) AS LineTotal
              FROM OrderItem i
              JOIN Product p ON p.ProductID = i.ProductID
              WHERE i.OrderID = @id;",
            new SqlParameter("@id", orderId));
    }
}
