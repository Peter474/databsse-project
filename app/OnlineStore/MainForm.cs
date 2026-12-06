using System.Drawing;
using System.Windows.Forms;

namespace OnlineStore
{
    // Every tab reloads its data from the database when the user opens it.
    public interface IReloadable
    {
        void Reload();
    }

    public class MainForm : Form
    {
        private readonly TabControl tabs = new TabControl { Dock = DockStyle.Fill };

        public MainForm()
        {
            Text = "Online Store & Inventory";
            Size = new Size(1100, 700);
            MinimumSize = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);

            AddTab("Products", new ProductsTab());
            AddTab("New Order", new NewOrderTab());
            AddTab("Orders", new OrdersTab());
            AddTab("Reports", new ReportsTab());
            Controls.Add(tabs);

            tabs.SelectedIndexChanged += (s, e) => ReloadCurrentTab();
            Shown += (s, e) => ReloadCurrentTab();
        }

        private void AddTab(string title, Control content)
        {
            var page = new TabPage(title);
            content.Dock = DockStyle.Fill;
            page.Controls.Add(content);
            tabs.TabPages.Add(page);
        }

        private void ReloadCurrentTab()
        {
            if (tabs.SelectedTab?.Controls[0] is IReloadable tab)
                Ui.Try(tab.Reload);
        }
    }
}
