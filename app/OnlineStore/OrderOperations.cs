using System;
using System.Collections.Generic;

namespace OnlineStore
{
    // One line of the cart sent from the UI. Discount is a fraction: 0.10 = 10%.
    public class CartLine
    {
        public int ProductID { get; }
        public int Quantity { get; }
        public decimal Discount { get; }

        public CartLine(int productId, int quantity, decimal discount)
        {
            ProductID = productId;
            Quantity = quantity;
            Discount = discount;
        }
    }

    // OWNER: Bernardo. Replace the three bodies. Keep the names and parameters,
    // because the UI calls them. Throw an exception on failure; the UI shows it.
    public static class OrderOperations
    {
        public static int CreateOrder(int customerId, int employeeId, string shipCity,
                                      string paymentMethod, List<CartLine> lines)
        {
            throw new NotImplementedException("CreateOrder is not connected yet.");
        }

        public static void CancelOrder(int orderId)
        {
            throw new NotImplementedException("CancelOrder is not connected yet.");
        }

        public static void DeleteOrder(int orderId)
        {
            throw new NotImplementedException("DeleteOrder is not connected yet.");
        }
    }
}
