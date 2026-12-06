using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace OnlineStore
{
    public class ProductsTab : UserControl, IReloadable
    {
        private readonly TextBox search = new TextBox { Width = 280 };
        private readonly DataGridView grid = Ui.Grid();

        public ProductsTab()
        {
            var bar = Ui.Bar();
            bar.Controls.AddRange(new Control[]
            {
                Ui.Label("Search:"), search,
                Ui.Button("Restock", Restock),
                Ui.Button("Edit Price", EditPrice),
                Ui.Button("Refresh", () => Ui.Try(Reload)),
                Ui.Label("Highlighted rows = low stock")
            });

            search.TextChanged += (s, e) => Ui.Try(Reload);
            grid.CellFormatting += HighlightLowStock;

            Controls.Add(grid);
            Controls.Add(bar);
        }

        // Reloading after every change makes the grid show what is really in the database.
        public void Reload() => grid.DataSource = ProductData.Search(search.Text);

        private void HighlightLowStock(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (grid.Rows[e.RowIndex].DataBoundItem is DataRowView view &&
                Convert.ToInt32(view["StockQty"]) <= Convert.ToInt32(view["ReorderLevel"]))
                e.CellStyle.BackColor = Color.MistyRose;
        }

        private void Restock()
        {
            DataRow row = Ui.SelectedRow(grid);
            if (row == null) { Ui.Warn("Please select a product first."); return; }

            int id = (int)row["ProductID"];
            string name = (string)row["ProductName"];
            decimal? quantity = Ui.AskNumber("Restock", "Quantity to add to: " + name, 10, 1, 100000, 0);
            if (quantity == null) return;

            if (Ui.Try(() => ProductData.Restock(id, (int)quantity.Value)))
            {
                Ui.Try(Reload);
                Ui.Info("Stock updated and a Purchase movement was recorded.");
            }
        }

        private void EditPrice()
        {
            DataRow row = Ui.SelectedRow(grid);
            if (row == null) { Ui.Warn("Please select a product first."); return; }

            int id = (int)row["ProductID"];
            string name = (string)row["ProductName"];
            decimal current = Convert.ToDecimal(row["UnitPrice"]);
            decimal? price = Ui.AskNumber("Edit Price", "New price for: " + name, current, 0, 10000000, 2);
            if (price == null) return;

            if (Ui.Try(() => ProductData.UpdatePrice(id, price.Value)))
            {
                Ui.Try(Reload);
                Ui.Info("Price updated. Old orders keep their original price.");
            }
        }
    }
}
