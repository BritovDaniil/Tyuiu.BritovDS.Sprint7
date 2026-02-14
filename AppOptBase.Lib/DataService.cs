namespace AppOptBase.Lib
{
    public class DataService
    {
        private List<Product> _products = new();
        private List<Supplier> _suppliers = new();

        public IReadOnlyList<Product> Products => _products.AsReadOnly();
        public IReadOnlyList<Supplier> Suppliers => _suppliers.AsReadOnly();

        // ---- Products CRUD ----

        public ValidationResult ValidateAndAddProduct(Product product)
        {
            var result = DataValidator.ValidateProduct(product);
            if (!result.IsValid)
                return result;

            var uniqueness = DataValidator.ValidateProductUniqueness(product, _products);
            if (!uniqueness.IsValid)
                return uniqueness;

            _products.Add(product);
            return result;
        }

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public ValidationResult ValidateAndUpdateProduct(int index, Product product)
        {
            if (index < 0 || index >= _products.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            var result = DataValidator.ValidateProduct(product);
            if (!result.IsValid)
                return result;

            var uniqueness = DataValidator.ValidateProductUniqueness(product, _products, excludeIndex: index);
            if (!uniqueness.IsValid)
                return uniqueness;

            _products[index] = product;
            return result;
        }

        public void UpdateProduct(int index, Product product)
        {
            if (index < 0 || index >= _products.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            _products[index] = product;
        }

        public void RemoveProduct(int index)
        {
            if (index < 0 || index >= _products.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            _products.RemoveAt(index);
        }

        // ---- Suppliers CRUD ----

        public ValidationResult ValidateAndAddSupplier(Supplier supplier)
        {
            var result = DataValidator.ValidateSupplier(supplier);
            if (!result.IsValid)
                return result;

            var uniqueness = DataValidator.ValidateSupplierUniqueness(supplier, _suppliers);
            if (!uniqueness.IsValid)
                return uniqueness;

            _suppliers.Add(supplier);
            return result;
        }

        public void AddSupplier(Supplier supplier)
        {
            _suppliers.Add(supplier);
        }

        public ValidationResult ValidateAndUpdateSupplier(int index, Supplier supplier)
        {
            if (index < 0 || index >= _suppliers.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            var result = DataValidator.ValidateSupplier(supplier);
            if (!result.IsValid)
                return result;

            var uniqueness = DataValidator.ValidateSupplierUniqueness(supplier, _suppliers, excludeIndex: index);
            if (!uniqueness.IsValid)
                return uniqueness;

            _suppliers[index] = supplier;
            return result;
        }

        public void UpdateSupplier(int index, Supplier supplier)
        {
            if (index < 0 || index >= _suppliers.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            _suppliers[index] = supplier;
        }

        public void RemoveSupplier(int index)
        {
            if (index < 0 || index >= _suppliers.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            _suppliers.RemoveAt(index);
        }

        // ---- CSV persistence ----

        public void SaveProducts(string filePath)
        {
            var lines = _products.Select(p => p.ToCsvLine());
            File.WriteAllLines(filePath, lines);
        }

        public void LoadProducts(string filePath)
        {
            if (!File.Exists(filePath))
                return;
            _products = File.ReadAllLines(filePath)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(Product.FromCsvLine)
                .ToList();
        }

        public void SaveSuppliers(string filePath)
        {
            var lines = _suppliers.Select(s => s.ToCsvLine());
            File.WriteAllLines(filePath, lines);
        }

        public void LoadSuppliers(string filePath)
        {
            if (!File.Exists(filePath))
                return;
            _suppliers = File.ReadAllLines(filePath)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(Supplier.FromCsvLine)
                .ToList();
        }

        // ---- Search ----

        public List<Product> SearchProducts(string query)
        {
            var q = query.ToLower();
            return _products.Where(p =>
                p.Name.ToLower().Contains(q) ||
                p.Description.ToLower().Contains(q) ||
                p.Category.ToLower().Contains(q) ||
                p.Code.ToString().Contains(q)).ToList();
        }

        public List<Supplier> SearchSuppliers(string query)
        {
            var q = query.ToLower();
            return _suppliers.Where(s =>
                s.FullName.ToLower().Contains(q) ||
                s.Phone.ToLower().Contains(q) ||
                s.Address.ToLower().Contains(q) ||
                s.Number.ToString().Contains(q)).ToList();
        }

        // ---- Sort ----

        public List<Product> SortProducts(string field, bool ascending = true)
        {
            IEnumerable<Product> sorted = field.ToLower() switch
            {
                "code" => ascending ? _products.OrderBy(p => p.Code) : _products.OrderByDescending(p => p.Code),
                "name" => ascending ? _products.OrderBy(p => p.Name) : _products.OrderByDescending(p => p.Name),
                "quantity" => ascending ? _products.OrderBy(p => p.Quantity) : _products.OrderByDescending(p => p.Quantity),
                "unitprice" => ascending ? _products.OrderBy(p => p.UnitPrice) : _products.OrderByDescending(p => p.UnitPrice),
                "totalcost" => ascending ? _products.OrderBy(p => p.TotalCost) : _products.OrderByDescending(p => p.TotalCost),
                "unitweight" => ascending ? _products.OrderBy(p => p.UnitWeight) : _products.OrderByDescending(p => p.UnitWeight),
                "category" => ascending ? _products.OrderBy(p => p.Category) : _products.OrderByDescending(p => p.Category),
                "suppliernumber" => ascending ? _products.OrderBy(p => p.SupplierNumber) : _products.OrderByDescending(p => p.SupplierNumber),
                _ => _products
            };
            return sorted.ToList();
        }

        public List<Supplier> SortSuppliers(string field, bool ascending = true)
        {
            IEnumerable<Supplier> sorted = field.ToLower() switch
            {
                "number" => ascending ? _suppliers.OrderBy(s => s.Number) : _suppliers.OrderByDescending(s => s.Number),
                "fullname" => ascending ? _suppliers.OrderBy(s => s.FullName) : _suppliers.OrderByDescending(s => s.FullName),
                "deliverydays" => ascending ? _suppliers.OrderBy(s => s.DeliveryDays) : _suppliers.OrderByDescending(s => s.DeliveryDays),
                "deliveryquantity" => ascending ? _suppliers.OrderBy(s => s.DeliveryQuantity) : _suppliers.OrderByDescending(s => s.DeliveryQuantity),
                _ => _suppliers
            };
            return sorted.ToList();
        }

        // ---- Filter ----

        public List<Product> FilterProductsByPrice(decimal minPrice, decimal maxPrice)
        {
            return _products.Where(p => p.UnitPrice >= minPrice && p.UnitPrice <= maxPrice).ToList();
        }

        public List<Product> FilterProductsByQuantity(int minQty, int maxQty)
        {
            return _products.Where(p => p.Quantity >= minQty && p.Quantity <= maxQty).ToList();
        }

        public List<Product> GetLowStockProducts()
        {
            return _products.Where(p => p.IsLowStock && p.MinStock > 0).ToList();
        }

        public List<Product> GetProductsBySupplier(int supplierNumber)
        {
            return _products.Where(p => p.SupplierNumber == supplierNumber).ToList();
        }

        public List<Product> GetProductsByCategory(string category)
        {
            var cat = category.ToLower();
            return _products.Where(p => p.Category.ToLower() == cat).ToList();
        }

        public List<string> GetDistinctCategories()
        {
            return _products
                .Where(p => !string.IsNullOrWhiteSpace(p.Category))
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        public string GetSupplierNameByNumber(int supplierNumber)
        {
            var supplier = _suppliers.FirstOrDefault(s => s.Number == supplierNumber);
            return supplier?.FullName ?? string.Empty;
        }

        // ---- Statistics ----

        public int ProductCount() => _products.Count;

        public decimal ProductTotalValue() => _products.Sum(p => p.TotalCost);

        public decimal ProductAveragePrice() => _products.Count > 0 ? _products.Average(p => p.UnitPrice) : 0;

        public decimal ProductMinPrice() => _products.Count > 0 ? _products.Min(p => p.UnitPrice) : 0;

        public decimal ProductMaxPrice() => _products.Count > 0 ? _products.Max(p => p.UnitPrice) : 0;

        public int ProductTotalQuantity() => _products.Sum(p => p.Quantity);

        public decimal ProductTotalWeight() => _products.Sum(p => p.TotalWeight);

        public decimal ProductAverageWeight() => _products.Count > 0 ? _products.Average(p => p.UnitWeight) : 0;

        public int LowStockProductCount() => _products.Count(p => p.IsLowStock && p.MinStock > 0);

        public int CategoryCount() => GetDistinctCategories().Count;

        public int SupplierCount() => _suppliers.Count;

        public double SupplierAverageDeliveryDays() => _suppliers.Count > 0 ? _suppliers.Average(s => s.DeliveryDays) : 0;

        public int SupplierTotalDeliveryQuantity() => _suppliers.Sum(s => s.DeliveryQuantity);
    }
}
