using System;
using System.Data;
using System.Windows.Forms;

namespace OnlineStore
{
    public class OrdersTab : UserControl, IReloadable
    {
        private readonly DataGridView orders = Ui.Grid();
        private readonly DataGridView items = Ui.Grid();

        public OrdersTab()
        {
            var bar = Ui.Bar();
            bar.Controls.AddRange(new Control[]
            {
                Ui.Button("Cancel Order", CancelOrder),
                Ui.Button("Delete Order", DeleteOrder),
                Ui.Button("Refresh", () => Ui.Try(Reload)),
                Ui.Label("Select an order to see its items.")
            });

            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
            split.Panel1.Controls.Add(orders);
            split.Panel2.Controls.Add(items);

            orders.SelectionChanged += (s, e) => ShowItems();

            Controls.Add(split);
            Controls.Add(bar);
        }

        public void Reload()
        {
            items.DataSource = null;
            orders.DataSource = ScreenData.Orders();
        }

        private void ShowItems()
        {
            DataRow row = Ui.SelectedRow(orders);
            if (row == null) { items.DataSource = null; return; }
            Ui.Try(() => items.DataSource = ScreenData.OrderItems((int)row["OrderID"]));
        }

        private void CancelOrder()
        {
            DataRow row = Ui.SelectedRow(orders);
            if (row == null) { Ui.Warn("Please select an order first."); return; }

            int id = (int)row["OrderID"];
            string status = (string)row["Status"];
            if (status == "Delivered" || status == "Cancelled")
            { Ui.Warn($"An order that is {status} cannot be cancelled."); return; }
            if (!Ui.Confirm($"Cancel order #{id}?")) return;

            Run(() => OrderOperations.CancelOrder(id), $"Order #{id} was cancelled.");
        }

        private void DeleteOrder()
        {
            DataRow row = Ui.SelectedRow(orders);
            if (row == null) { Ui.Warn("Please select an order first."); return; }

            int id = (int)row["OrderID"];
            if (!Ui.Confirm($"Delete order #{id} permanently?")) return;

            Run(() => OrderOperations.DeleteOrder(id), $"Order #{id} was deleted.");
        }

        private void Run(Action operation, string successMessage)
        {
            bool done = Ui.Try(operation);
            Ui.Try(Reload);
            if (done) Ui.Info(successMessage);
        }
    }
}
