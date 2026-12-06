namespace OnlineStore
{
    public class Report
    {
        public string Name { get; }
        public string Sql { get; }
        public bool NeedsProduct { get; }

        public Report(string name, string sql, bool needsProduct = false)
        {
            Name = name;
            Sql = sql;
            NeedsProduct = needsProduct;
        }

        public override string ToString() => Name;   // text shown in the list
    }

    // OWNER: Peter Emad. Paste each SELECT between the quotes: @"SELECT ..."
    // The last report receives the parameter @ProductID.
    public static class ReportQueries
    {
        public static readonly Report[] All =
        {
            new Report("1. Product catalog with category and supplier", @""),
            new Report("2. Products at or below reorder level", @""),
            new Report("3. Revenue per category (without cancelled orders)", @""),
            new Report("4. Top 5 customers by amount paid", @""),
            new Report("5. Orders overview (customer, employee, item count)", @""),
            new Report("6. Monthly revenue", @""),
            new Report("7. Products never sold", @""),
            new Report("8. Payments by method and status", @""),
            new Report("9. Suppliers with more than one product and stock value", @""),
            new Report("10. Top 10 best-selling products", @""),
            new Report("11. Orders above the average total", @""),
            new Report("12. Stock movement history of a product", @"", true)
        };
    }
}
