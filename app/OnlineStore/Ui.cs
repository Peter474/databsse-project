using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace OnlineStore
{
    // Small helpers shared by all tabs.
    public static class Ui
    {
        // Runs any database action and shows a clear message instead of crashing.
        public static bool Try(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (SqlException ex)
            {
                Error("Database error:\n" + ex.Message);
            }
            catch (Exception ex)
            {
                Error(ex.Message);
            }
            return false;
        }

        public static void Info(string text) =>
            MessageBox.Show(text, "Online Store", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Warn(string text) =>
            MessageBox.Show(text, "Online Store", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Error(string text) =>
            MessageBox.Show(text, "Online Store", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirm(string text) =>
            MessageBox.Show(text, "Please confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        public static DataGridView Grid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };
            // Nothing is selected until the user clicks a row.
            grid.DataBindingComplete += (s, e) =>
            {
                grid.ClearSelection();
                // WinForms may select the first row again after binding, so clear once more.
                if (grid.IsHandleCreated) grid.BeginInvoke(new Action(grid.ClearSelection));
            };
            return grid;
        }

        // The data row the user selected, or null if nothing is selected.
        public static DataRow SelectedRow(DataGridView grid)
        {
            if (grid.SelectedRows.Count == 0) return null;
            return (grid.SelectedRows[0].DataBoundItem as DataRowView)?.Row;
        }

        public static FlowLayoutPanel Bar() => new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(6)
        };

        public static Label Label(string text) => new Label
        {
            Text = text,
            AutoSize = true,
            Margin = new Padding(6, 8, 2, 0)
        };

        public static Button Button(string text, Action onClick)
        {
            var button = new Button { Text = text, AutoSize = true, Padding = new Padding(8, 2, 8, 2) };
            button.Click += (s, e) => onClick();
            return button;
        }

        public static ComboBox Combo(int width) => new ComboBox
        {
            Width = width,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        // Fills a ComboBox and keeps the previous choice if it still exists.
        public static void Bind(ComboBox combo, DataTable table, string display, string value)
        {
            object previous = combo.SelectedValue;
            combo.DataSource = null;
            combo.DisplayMember = display;   // what the user sees (name)
            combo.ValueMember = value;       // what the code uses (ID)
            combo.DataSource = table;
            if (previous != null) combo.SelectedValue = previous;
            if (combo.SelectedIndex < 0 && table.Rows.Count > 0) combo.SelectedIndex = 0;
        }

        // Asks for one number. Returns null if the user cancels.
        public static decimal? AskNumber(string title, string prompt, decimal initial,
                                         decimal min, decimal max, int decimals)
        {
            using var form = new Form
            {
                Text = title,
                ClientSize = new Size(380, 140),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                Font = new Font("Segoe UI", 10)
            };
            var label = new Label { Text = prompt, Location = new Point(15, 12), Size = new Size(350, 40) };
            var number = new NumericUpDown
            {
                Location = new Point(15, 55),
                Width = 350,
                Minimum = min,
                Maximum = max,
                DecimalPlaces = decimals,
                Value = Math.Min(Math.Max(initial, min), max)
            };
            var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(185, 95), Size = new Size(85, 32) };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(280, 95), Size = new Size(85, 32) };
            form.Controls.AddRange(new Control[] { label, number, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;
            return form.ShowDialog() == DialogResult.OK ? number.Value : (decimal?)null;
        }
    }
}
