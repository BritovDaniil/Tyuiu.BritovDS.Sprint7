namespace AppOptBase.Lib
{
    public class Product
    {
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal UnitWeight { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Unit { get; set; } = "шт.";
        public int SupplierNumber { get; set; }
        public int MinStock { get; set; }

        public decimal TotalCost => Quantity * UnitPrice;
        public decimal TotalWeight => Quantity * UnitWeight;
        public bool IsLowStock => Quantity <= MinStock;

        public string ToCsvLine()
        {
            return $"{Code};{EscapeCsv(Name)};{Quantity};{UnitPrice};{EscapeCsv(Description)};{UnitWeight};{EscapeCsv(Category)};{EscapeCsv(Unit)};{SupplierNumber};{MinStock}";
        }

        public static Product FromCsvLine(string line)
        {
            var parts = line.Split(';');
            return new Product
            {
                Code = int.Parse(parts[0]),
                Name = UnescapeCsv(parts[1]),
                Quantity = int.Parse(parts[2]),
                UnitPrice = decimal.Parse(parts[3]),
                Description = parts.Length > 4 ? UnescapeCsv(parts[4]) : string.Empty,
                UnitWeight = parts.Length > 5 ? decimal.Parse(parts[5]) : 0,
                Category = parts.Length > 6 ? UnescapeCsv(parts[6]) : string.Empty,
                Unit = parts.Length > 7 ? UnescapeCsv(parts[7]) : "шт.",
                SupplierNumber = parts.Length > 8 ? int.Parse(parts[8]) : 0,
                MinStock = parts.Length > 9 ? int.Parse(parts[9]) : 0
            };
        }

        private static string EscapeCsv(string value)
        {
            return value.Replace(";", "\\;");
        }

        private static string UnescapeCsv(string value)
        {
            return value.Replace("\\;", ";");
        }
    }
}
