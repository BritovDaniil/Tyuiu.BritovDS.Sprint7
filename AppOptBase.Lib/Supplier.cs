namespace AppOptBase.Lib
{
    public class Supplier
    {
        public int Number { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int DeliveryDays { get; set; }
        public int DeliveryQuantity { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public string ToCsvLine()
        {
            return $"{Number};{EscapeCsv(FullName)};{DeliveryDays};{DeliveryQuantity};{EscapeCsv(Phone)};{EscapeCsv(Address)}";
        }

        public static Supplier FromCsvLine(string line)
        {
            var parts = line.Split(';');
            return new Supplier
            {
                Number = int.Parse(parts[0]),
                FullName = UnescapeCsv(parts[1]),
                DeliveryDays = int.Parse(parts[2]),
                DeliveryQuantity = int.Parse(parts[3]),
                Phone = parts.Length > 4 ? UnescapeCsv(parts[4]) : string.Empty,
                Address = parts.Length > 5 ? UnescapeCsv(parts[5]) : string.Empty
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
