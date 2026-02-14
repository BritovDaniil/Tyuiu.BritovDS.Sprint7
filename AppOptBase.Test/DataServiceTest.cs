using AppOptBase.Lib;

namespace AppOptBase.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private DataService _service = null!;

        [TestInitialize]
        public void Setup()
        {
            _service = new DataService();
        }

        // ---- Product CRUD ----

        [TestMethod]
        public void AddProduct_ShouldIncreaseCount()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m, Description = "2.5%" });
            Assert.AreEqual(1, _service.ProductCount());
        }

        [TestMethod]
        public void UpdateProduct_ShouldChangeData()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m });
            _service.UpdateProduct(0, new Product { Code = 1, Name = "Молоко 3.2%", Quantity = 40, UnitPrice = 99.90m });
            Assert.AreEqual("Молоко 3.2%", _service.Products[0].Name);
            Assert.AreEqual(40, _service.Products[0].Quantity);
        }

        [TestMethod]
        public void RemoveProduct_ShouldDecreaseCount()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m });
            _service.RemoveProduct(0);
            Assert.AreEqual(0, _service.ProductCount());
        }

        [TestMethod]
        public void RemoveProduct_InvalidIndex_ShouldThrow()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _service.RemoveProduct(0));
        }

        // ---- Supplier CRUD ----

        [TestMethod]
        public void AddSupplier_ShouldIncreaseCount()
        {
            _service.AddSupplier(new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100 });
            Assert.AreEqual(1, _service.SupplierCount());
        }

        [TestMethod]
        public void UpdateSupplier_ShouldChangeData()
        {
            _service.AddSupplier(new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100 });
            _service.UpdateSupplier(0, new Supplier { Number = 1, FullName = "Петров П.П.", DeliveryDays = 3, DeliveryQuantity = 200 });
            Assert.AreEqual("Петров П.П.", _service.Suppliers[0].FullName);
        }

        [TestMethod]
        public void RemoveSupplier_ShouldDecreaseCount()
        {
            _service.AddSupplier(new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100 });
            _service.RemoveSupplier(0);
            Assert.AreEqual(0, _service.SupplierCount());
        }

        // ---- CSV persistence ----

        [TestMethod]
        public void SaveAndLoadProducts_ShouldPreserveData()
        {
            var path = Path.GetTempFileName();
            try
            {
                _service.AddProduct(new Product { Code = 1, Name = "Хлеб", Quantity = 200, UnitPrice = 45.00m, Description = "Белый", Category = "Хлебобулочные", Unit = "шт.", UnitWeight = 0.4m, SupplierNumber = 1, MinStock = 50 });
                _service.AddProduct(new Product { Code = 2, Name = "Масло", Quantity = 80, UnitPrice = 120.50m, Description = "Сливочное", Category = "Молочные", Unit = "уп.", UnitWeight = 0.2m, SupplierNumber = 2, MinStock = 20 });
                _service.SaveProducts(path);

                var service2 = new DataService();
                service2.LoadProducts(path);
                Assert.AreEqual(2, service2.ProductCount());
                Assert.AreEqual("Хлеб", service2.Products[0].Name);
                Assert.AreEqual(120.50m, service2.Products[1].UnitPrice);
                Assert.AreEqual("Хлебобулочные", service2.Products[0].Category);
                Assert.AreEqual(0.4m, service2.Products[0].UnitWeight);
                Assert.AreEqual("шт.", service2.Products[0].Unit);
                Assert.AreEqual(1, service2.Products[0].SupplierNumber);
                Assert.AreEqual(50, service2.Products[0].MinStock);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void SaveAndLoadSuppliers_ShouldPreserveData()
        {
            var path = Path.GetTempFileName();
            try
            {
                _service.AddSupplier(new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100, Phone = "+7 (912) 345-67-89", Address = "г. Тюмень" });
                _service.SaveSuppliers(path);

                var service2 = new DataService();
                service2.LoadSuppliers(path);
                Assert.AreEqual(1, service2.SupplierCount());
                Assert.AreEqual("Иванов И.И.", service2.Suppliers[0].FullName);
                Assert.AreEqual("+7 (912) 345-67-89", service2.Suppliers[0].Phone);
                Assert.AreEqual("г. Тюмень", service2.Suppliers[0].Address);
            }
            finally
            {
                File.Delete(path);
            }
        }

        // ---- Search ----

        [TestMethod]
        public void SearchProducts_ShouldFindByName()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m });
            _service.AddProduct(new Product { Code = 2, Name = "Хлеб", Quantity = 200, UnitPrice = 45.00m });
            var result = _service.SearchProducts("молоко");
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Молоко", result[0].Name);
        }

        [TestMethod]
        public void SearchSuppliers_ShouldFindByName()
        {
            _service.AddSupplier(new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100 });
            _service.AddSupplier(new Supplier { Number = 2, FullName = "Петров П.П.", DeliveryDays = 3, DeliveryQuantity = 50 });
            var result = _service.SearchSuppliers("петров");
            Assert.AreEqual(1, result.Count);
        }

        // ---- Sort ----

        [TestMethod]
        public void SortProducts_ByName_Ascending()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Яблоко", Quantity = 10, UnitPrice = 80m });
            _service.AddProduct(new Product { Code = 2, Name = "Апельсин", Quantity = 20, UnitPrice = 100m });
            var sorted = _service.SortProducts("name", true);
            Assert.AreEqual("Апельсин", sorted[0].Name);
            Assert.AreEqual("Яблоко", sorted[1].Name);
        }

        [TestMethod]
        public void SortProducts_ByPrice_Descending()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Хлеб", Quantity = 10, UnitPrice = 45m });
            _service.AddProduct(new Product { Code = 2, Name = "Масло", Quantity = 20, UnitPrice = 120m });
            var sorted = _service.SortProducts("unitprice", false);
            Assert.AreEqual("Масло", sorted[0].Name);
        }

        // ---- Filter ----

        [TestMethod]
        public void FilterProductsByPrice_ShouldReturnInRange()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Хлеб", Quantity = 200, UnitPrice = 45m });
            _service.AddProduct(new Product { Code = 2, Name = "Масло", Quantity = 80, UnitPrice = 120m });
            _service.AddProduct(new Product { Code = 3, Name = "Икра", Quantity = 10, UnitPrice = 500m });
            var result = _service.FilterProductsByPrice(40m, 130m);
            Assert.AreEqual(2, result.Count);
        }

        [TestMethod]
        public void FilterProductsByQuantity_ShouldReturnInRange()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Хлеб", Quantity = 200, UnitPrice = 45m });
            _service.AddProduct(new Product { Code = 2, Name = "Масло", Quantity = 80, UnitPrice = 120m });
            var result = _service.FilterProductsByQuantity(100, 300);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Хлеб", result[0].Name);
        }

        // ---- Statistics ----

        [TestMethod]
        public void ProductStatistics_ShouldBeCorrect()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Хлеб", Quantity = 200, UnitPrice = 50m });
            _service.AddProduct(new Product { Code = 2, Name = "Масло", Quantity = 100, UnitPrice = 100m });

            Assert.AreEqual(2, _service.ProductCount());
            Assert.AreEqual(20000m, _service.ProductTotalValue());
            Assert.AreEqual(75m, _service.ProductAveragePrice());
            Assert.AreEqual(50m, _service.ProductMinPrice());
            Assert.AreEqual(100m, _service.ProductMaxPrice());
            Assert.AreEqual(300, _service.ProductTotalQuantity());
        }

        [TestMethod]
        public void SupplierStatistics_ShouldBeCorrect()
        {
            _service.AddSupplier(new Supplier { Number = 1, FullName = "Иванов", DeliveryDays = 4, DeliveryQuantity = 100 });
            _service.AddSupplier(new Supplier { Number = 2, FullName = "Петров", DeliveryDays = 6, DeliveryQuantity = 200 });

            Assert.AreEqual(2, _service.SupplierCount());
            Assert.AreEqual(5.0, _service.SupplierAverageDeliveryDays());
            Assert.AreEqual(300, _service.SupplierTotalDeliveryQuantity());
        }

        // ---- Product TotalCost ----

        [TestMethod]
        public void ProductTotalCost_ShouldBeCalculated()
        {
            var p = new Product { Code = 1, Name = "Тест", Quantity = 10, UnitPrice = 25.5m };
            Assert.AreEqual(255.0m, p.TotalCost);
        }

        // ---- Empty statistics ----

        [TestMethod]
        public void EmptyStatistics_ShouldReturnZero()
        {
            Assert.AreEqual(0, _service.ProductCount());
            Assert.AreEqual(0m, _service.ProductAveragePrice());
            Assert.AreEqual(0m, _service.ProductMinPrice());
            Assert.AreEqual(0m, _service.ProductMaxPrice());
            Assert.AreEqual(0.0, _service.SupplierAverageDeliveryDays());
            Assert.AreEqual(0m, _service.ProductTotalWeight());
            Assert.AreEqual(0m, _service.ProductAverageWeight());
            Assert.AreEqual(0, _service.LowStockProductCount());
            Assert.AreEqual(0, _service.CategoryCount());
        }

        // ---- Product new fields ----

        [TestMethod]
        public void ProductTotalWeight_ShouldBeCalculated()
        {
            var p = new Product { Code = 1, Name = "Тест", Quantity = 10, UnitPrice = 25.5m, UnitWeight = 0.5m };
            Assert.AreEqual(5.0m, p.TotalWeight);
        }

        [TestMethod]
        public void ProductIsLowStock_ShouldDetect()
        {
            var p = new Product { Code = 1, Name = "Тест", Quantity = 5, UnitPrice = 10m, MinStock = 10 };
            Assert.IsTrue(p.IsLowStock);
        }

        [TestMethod]
        public void ProductIsLowStock_WhenAboveMin_ShouldBeFalse()
        {
            var p = new Product { Code = 1, Name = "Тест", Quantity = 50, UnitPrice = 10m, MinStock = 10 };
            Assert.IsFalse(p.IsLowStock);
        }

        // ---- GetLowStockProducts ----

        [TestMethod]
        public void GetLowStockProducts_ShouldReturnOnlyLow()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 5, UnitPrice = 89m, MinStock = 10 });
            _service.AddProduct(new Product { Code = 2, Name = "Хлеб", Quantity = 100, UnitPrice = 45m, MinStock = 20 });
            _service.AddProduct(new Product { Code = 3, Name = "Масло", Quantity = 3, UnitPrice = 135m, MinStock = 5 });
            var low = _service.GetLowStockProducts();
            Assert.AreEqual(2, low.Count);
        }

        // ---- GetProductsBySupplier ----

        [TestMethod]
        public void GetProductsBySupplier_ShouldFilter()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89m, SupplierNumber = 1 });
            _service.AddProduct(new Product { Code = 2, Name = "Хлеб", Quantity = 100, UnitPrice = 45m, SupplierNumber = 2 });
            _service.AddProduct(new Product { Code = 3, Name = "Масло", Quantity = 80, UnitPrice = 135m, SupplierNumber = 1 });
            var result = _service.GetProductsBySupplier(1);
            Assert.AreEqual(2, result.Count);
        }

        // ---- GetProductsByCategory ----

        [TestMethod]
        public void GetProductsByCategory_ShouldFilter()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89m, Category = "Молочные" });
            _service.AddProduct(new Product { Code = 2, Name = "Хлеб", Quantity = 100, UnitPrice = 45m, Category = "Хлебобулочные" });
            _service.AddProduct(new Product { Code = 3, Name = "Масло", Quantity = 80, UnitPrice = 135m, Category = "Молочные" });
            var result = _service.GetProductsByCategory("Молочные");
            Assert.AreEqual(2, result.Count);
        }

        // ---- GetDistinctCategories ----

        [TestMethod]
        public void GetDistinctCategories_ShouldReturnUnique()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89m, Category = "Молочные" });
            _service.AddProduct(new Product { Code = 2, Name = "Хлеб", Quantity = 100, UnitPrice = 45m, Category = "Хлебобулочные" });
            _service.AddProduct(new Product { Code = 3, Name = "Масло", Quantity = 80, UnitPrice = 135m, Category = "Молочные" });
            var categories = _service.GetDistinctCategories();
            Assert.AreEqual(2, categories.Count);
            Assert.IsTrue(categories.Contains("Молочные"));
            Assert.IsTrue(categories.Contains("Хлебобулочные"));
        }

        // ---- GetSupplierNameByNumber ----

        [TestMethod]
        public void GetSupplierNameByNumber_ShouldReturnName()
        {
            _service.AddSupplier(new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100 });
            Assert.AreEqual("Иванов И.И.", _service.GetSupplierNameByNumber(1));
        }

        [TestMethod]
        public void GetSupplierNameByNumber_NotFound_ShouldReturnEmpty()
        {
            Assert.AreEqual(string.Empty, _service.GetSupplierNameByNumber(999));
        }

        // ---- Weight statistics ----

        [TestMethod]
        public void ProductWeightStatistics_ShouldBeCorrect()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Хлеб", Quantity = 200, UnitPrice = 50m, UnitWeight = 0.4m });
            _service.AddProduct(new Product { Code = 2, Name = "Масло", Quantity = 100, UnitPrice = 100m, UnitWeight = 0.2m });

            Assert.AreEqual(100m, _service.ProductTotalWeight());
            Assert.AreEqual(0.3m, _service.ProductAverageWeight());
        }

        // ---- Search by category ----

        [TestMethod]
        public void SearchProducts_ShouldFindByCategory()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89m, Category = "Молочные" });
            _service.AddProduct(new Product { Code = 2, Name = "Хлеб", Quantity = 200, UnitPrice = 45m, Category = "Хлебобулочные" });
            var result = _service.SearchProducts("молочн");
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Молоко", result[0].Name);
        }

        // ---- Search supplier by phone/address ----

        [TestMethod]
        public void SearchSuppliers_ShouldFindByPhone()
        {
            _service.AddSupplier(new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100, Phone = "+7 (912) 345-67-89" });
            _service.AddSupplier(new Supplier { Number = 2, FullName = "Петров П.П.", DeliveryDays = 3, DeliveryQuantity = 50, Phone = "+7 (922) 111-22-33" });
            var result = _service.SearchSuppliers("912");
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Иванов И.И.", result[0].FullName);
        }

        [TestMethod]
        public void SearchSuppliers_ShouldFindByAddress()
        {
            _service.AddSupplier(new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100, Address = "г. Тюмень" });
            _service.AddSupplier(new Supplier { Number = 2, FullName = "Петров П.П.", DeliveryDays = 3, DeliveryQuantity = 50, Address = "г. Москва" });
            var result = _service.SearchSuppliers("тюмень");
            Assert.AreEqual(1, result.Count);
        }

        // ---- Sort by new fields ----

        [TestMethod]
        public void SortProducts_ByCategory_Ascending()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89m, Category = "Молочные" });
            _service.AddProduct(new Product { Code = 2, Name = "Хлеб", Quantity = 200, UnitPrice = 45m, Category = "Бакалея" });
            var sorted = _service.SortProducts("category", true);
            Assert.AreEqual("Бакалея", sorted[0].Category);
            Assert.AreEqual("Молочные", sorted[1].Category);
        }

        [TestMethod]
        public void SortProducts_ByUnitWeight_Descending()
        {
            _service.AddProduct(new Product { Code = 1, Name = "Хлеб", Quantity = 10, UnitPrice = 45m, UnitWeight = 0.4m });
            _service.AddProduct(new Product { Code = 2, Name = "Мука", Quantity = 20, UnitPrice = 78m, UnitWeight = 2.0m });
            var sorted = _service.SortProducts("unitweight", false);
            Assert.AreEqual("Мука", sorted[0].Name);
        }
    }
}
