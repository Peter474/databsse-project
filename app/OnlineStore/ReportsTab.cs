using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace OnlineStore
{
    public class ReportsTab : UserControl, IReloadable
    {
        private readonly ComboBox reports = Ui.Combo(420);
        private readonly ComboBox product = Ui.Combo(280);
        private readonly Label productLabel = Ui.Label("Product:");
        private readonly Label count = Ui.Label("");
        private readonly DataGridView grid = Ui.Grid();

        public ReportsTab()
        {
            reports.Items.AddRange(ReportQueries.All);

            var bar = Ui.Bar();
            bar.Controls.AddRange(new Control[]
            {
                Ui.Label("Report:"), reports, productLabel, product,
                Ui.Button("Run", RunReport), count
            });

            reports.SelectedIndexChanged += (s, e) =>
            {
                bool needs = reports.SelectedItem is Report r && r.NeedsProduct;
                product.Visible = productLabel.Visible = needs;
                grid.DataSource = null;
                count.Text = "";
            };
            reports.SelectedIndex = 0;
            product.Visible = productLabel.Visible = false;

            Controls.Add(grid);
            Controls.Add(bar);
        }

        public void Reload() => Ui.Bind(product, ScreenData.ActiveProducts(), "ProductName", "ProductID");

        private void RunReport()
        {
            if (!(reports.SelectedItem is Report report)) { Ui.Warn("Please choose a report."); return; }
            if (string.IsNullOrWhiteSpace(report.Sql)) { Ui.Warn("The query for this report has not been added yet."); return; }
            if (report.NeedsProduct && product.SelectedValue == null) { Ui.Warn("Please choose a product."); return; }

            Ui.Try(() =>
            {
                DataTable result = report.NeedsProduct
                    ? Db.Query(report.Sql, new SqlParameter("@ProductID", (int)product.SelectedValue))
                    : Db.Query(report.Sql);
                grid.DataSource = result;
                count.Text = $"{result.Rows.Count} rows";
            });
        }
    }
}
