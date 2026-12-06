using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace OnlineStore
{
    public class NewOrderTab : UserControl, IReloadable
    {
        private readonly ComboBox customer = Ui.Combo(220);
        private readonly ComboBox employee = Ui.Combo(200);
        private readonly TextBox city = new TextBox { Width = 140 };
        private readonly ComboBox payment = Ui.Combo(170);
        private readonly ComboBox product = Ui.Combo(280);
        private readonly NumericUpDown quantity = new NumericUpDown { Width = 70, Minimum = 1, Maximum = 100000, Value = 1 };
        private readonly NumericUpDown discount = new NumericUpDown { Width = 70, Minimum = 0, Maximum = 90 };
        private readonly Label stock = Ui.Label("");
        private readonly Label total = Ui.Label("Total: 0.00");
        private readonly DataGridView grid = Ui.Grid();
        private readonly DataTable cart = new DataTable();

        public NewOrderTab()
        {
            cart.Columns.Add("ProductID", typeof(int));
            cart.Columns.Add("ProductName", typeof(string));
            cart.Columns.Add("Quantity", typeof(int));
            cart.Columns.Add("UnitPrice", typeof(decimal));
            cart.Columns.Add("Discount", typeof(decimal));   // 0.10 means 10%
            cart.Columns.Add("LineTotal", typeof(decimal));
            grid.DataSource = cart;

            payment.Items.AddRange(new object[] { "Credit Card", "PayPal", "Cash on Delivery", "Bank Transfer" });
            payment.SelectedIndex = 0;

            var orderBar = Ui.Bar();
            orderBar.Controls.AddRange(new Control[]
            {
                Ui.Label("Customer:"), customer,
                Ui.Label("Employee:"), employee,
                Ui.Label("Ship city:"), city,
                Ui.Label("Payment:"), payment
            });

            var itemBar = Ui.Bar();
            itemBar.Controls.AddRange(new Control[]
            {
                Ui.Label("Product:"), product,
                Ui.Label("Qty:"), quantity,
                Ui.Label("Discount %:"), discount,
                Ui.Button("Add to Cart", AddToCart),
                stock
            });

            var bottom = Ui.Bar();
            bottom.Dock = DockStyle.Bottom;
            bottom.Controls.AddRange(new Control[]
            {
                Ui.Button("Remove Item", RemoveItem),
                Ui.Button("Confirm Order", ConfirmOrder),
                total
            });

            // Suggest the customer's own city as the shipping city.
            customer.SelectedIndexChanged += (s, e) =>
            {
                if (customer.SelectedItem is DataRowView row) city.Text = row["City"].ToString();
            };
            product.SelectedIndexChanged += (s, e) => ShowStock();

            Controls.Add(grid);
            Controls.Add(itemBar);
            Controls.Add(orderBar);
            Controls.Add(bottom);
        }

        public void Reload()
        {
            string typedCity = city.Text;
            object previousCustomer = customer.SelectedValue;

            Ui.Bind(customer, ScreenData.Customers(), "FullName", "CustomerID");
            Ui.Bind(employee, ScreenData.Employees(), "FullName", "EmployeeID");
            Ui.Bind(product, ScreenData.ActiveProducts(), "ProductName", "ProductID");

            if (previousCustomer != null && Equals(previousCustomer, customer.SelectedValue))
                city.Text = typedCity;
            ShowStock();
        }

        private void ShowStock()
        {
            stock.Text = product.SelectedItem is DataRowView row
                ? $"Price: {row["UnitPrice"]:0.00}   In stock: {row["StockQty"]}"
                : "";
        }

        private void AddToCart()
        {
            if (!(product.SelectedItem is DataRowView item)) { Ui.Warn("Please choose a product."); return; }

            int id = (int)item["ProductID"];
            int qty = (int)quantity.Value;
            decimal price = Convert.ToDecimal(item["UnitPrice"]);
            decimal rate = discount.Value / 100m;

            // (OrderID, ProductID) is the primary key, so a product appears only once in an order.
            DataRow existing = null;
            foreach (DataRow row in cart.Rows)
                if ((int)row["ProductID"] == id) existing = row;

            int wanted = qty + (existing == null ? 0 : (int)existing["Quantity"]);
            if (wanted > Convert.ToInt32(item["StockQty"])) { Ui.Warn("Not enough stock for this quantity."); return; }

            if (existing == null)
            {
                cart.Rows.Add(id, item["ProductName"], wanted, price, rate, LineTotal(wanted, price, rate));
            }
            else
            {
                existing["Quantity"] = wanted;
                existing["UnitPrice"] = price;
                existing["Discount"] = rate;
                existing["LineTotal"] = LineTotal(wanted, price, rate);
            }
            ShowTotal();
        }

        private static decimal LineTotal(int qty, decimal price, decimal rate) =>
            Math.Round(qty * price * (1 - rate), 2);

        private void RemoveItem()
        {
            DataRow row = Ui.SelectedRow(grid);
            if (row == null) { Ui.Warn("Please select an item in the cart first."); return; }
            cart.Rows.Remove(row);
            ShowTotal();
        }

        private void ShowTotal()
        {
            decimal sum = 0;
            foreach (DataRow row in cart.Rows) sum += (decimal)row["LineTotal"];
            total.Text = $"Total: {sum:0.00}";
        }

        private void ConfirmOrder()
        {
            if (customer.SelectedValue == null || employee.SelectedValue == null)
            { Ui.Warn("Please choose a customer and an employee."); return; }
            if (string.IsNullOrWhiteSpace(city.Text)) { Ui.Warn("Please enter the shipping city."); return; }
            if (cart.Rows.Count == 0) { Ui.Warn("The cart is empty."); return; }

            var lines = new List<CartLine>();
            foreach (DataRow row in cart.Rows)
                lines.Add(new CartLine((int)row["ProductID"], (int)row["Quantity"], (decimal)row["Discount"]));

            int orderId = 0;
            bool saved = Ui.Try(() => orderId = OrderOperations.CreateOrder(
                (int)customer.SelectedValue, (int)employee.SelectedValue,
                city.Text.Trim(), (string)payment.SelectedItem, lines));

            if (!saved) return;       // keep the cart so the user can fix it
            cart.Clear();
            ShowTotal();
            Ui.Try(Reload);           // stock numbers changed
            Ui.Info($"Order #{orderId} was created.");
        }
    }
}
