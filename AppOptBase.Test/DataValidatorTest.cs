using AppOptBase.Lib;

namespace AppOptBase.Test
{
    [TestClass]
    public sealed class DataValidatorTest
    {
        // ---- Product validation ----

        [TestMethod]
        public void ValidateProduct_ValidData_ShouldBeValid()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m, Description = "2.5%" };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(0, result.Errors.Count);
        }

        [TestMethod]
        public void ValidateProduct_ZeroCode_ShouldFail()
        {
            var product = new Product { Code = 0, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Код")));
        }

        [TestMethod]
        public void ValidateProduct_NegativeCode_ShouldFail()
        {
            var product = new Product { Code = -5, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
        }

        [TestMethod]
        public void ValidateProduct_EmptyName_ShouldFail()
        {
            var product = new Product { Code = 1, Name = "", Quantity = 50, UnitPrice = 89.90m };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Название")));
        }

        [TestMethod]
        public void ValidateProduct_WhitespaceName_ShouldFail()
        {
            var product = new Product { Code = 1, Name = "   ", Quantity = 50, UnitPrice = 89.90m };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
        }

        [TestMethod]
        public void ValidateProduct_NameTooLong_ShouldFail()
        {
            var product = new Product { Code = 1, Name = new string('А', 201), Quantity = 50, UnitPrice = 89.90m };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("200")));
        }

        [TestMethod]
        public void ValidateProduct_NegativeQuantity_ShouldFail()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = -10, UnitPrice = 89.90m };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Количество")));
        }

        [TestMethod]
        public void ValidateProduct_ZeroQuantity_ShouldBeValid()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 0, UnitPrice = 89.90m };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void ValidateProduct_NegativePrice_ShouldFail()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = -10m };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Цена")));
        }

        [TestMethod]
        public void ValidateProduct_ZeroPrice_ShouldBeValid()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 0m };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void ValidateProduct_DescriptionTooLong_ShouldFail()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m, Description = new string('Б', 501) };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("500")));
        }

        [TestMethod]
        public void ValidateProduct_MultipleErrors_ShouldCollectAll()
        {
            var product = new Product { Code = -1, Name = "", Quantity = -5, UnitPrice = -10m, UnitWeight = -1m, MinStock = -1 };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Count >= 5);
        }

        // ---- Supplier validation ----

        [TestMethod]
        public void ValidateSupplier_ValidData_ShouldBeValid()
        {
            var supplier = new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100 };
            var result = DataValidator.ValidateSupplier(supplier);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void ValidateSupplier_ZeroNumber_ShouldFail()
        {
            var supplier = new Supplier { Number = 0, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100 };
            var result = DataValidator.ValidateSupplier(supplier);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Номер")));
        }

        [TestMethod]
        public void ValidateSupplier_EmptyFullName_ShouldFail()
        {
            var supplier = new Supplier { Number = 1, FullName = "", DeliveryDays = 5, DeliveryQuantity = 100 };
            var result = DataValidator.ValidateSupplier(supplier);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("ФИО")));
        }

        [TestMethod]
        public void ValidateSupplier_FullNameTooLong_ShouldFail()
        {
            var supplier = new Supplier { Number = 1, FullName = new string('А', 151), DeliveryDays = 5, DeliveryQuantity = 100 };
            var result = DataValidator.ValidateSupplier(supplier);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("150")));
        }

        [TestMethod]
        public void ValidateSupplier_ZeroDeliveryDays_ShouldFail()
        {
            var supplier = new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 0, DeliveryQuantity = 100 };
            var result = DataValidator.ValidateSupplier(supplier);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Срок")));
        }

        [TestMethod]
        public void ValidateSupplier_NegativeDeliveryQuantity_ShouldFail()
        {
            var supplier = new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = -50 };
            var result = DataValidator.ValidateSupplier(supplier);
            Assert.IsFalse(result.IsValid);
        }

        // ---- Uniqueness checks ----

        [TestMethod]
        public void ValidateProductUniqueness_DuplicateCode_ShouldFail()
        {
            var existing = new List<Product>
            {
                new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m },
                new Product { Code = 2, Name = "Хлеб", Quantity = 200, UnitPrice = 45.00m }
            };
            var newProduct = new Product { Code = 1, Name = "Кефир", Quantity = 30, UnitPrice = 70m };
            var result = DataValidator.ValidateProductUniqueness(newProduct, existing);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("уже существует")));
        }

        [TestMethod]
        public void ValidateProductUniqueness_UniqueCode_ShouldBeValid()
        {
            var existing = new List<Product>
            {
                new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m }
            };
            var newProduct = new Product { Code = 2, Name = "Кефир", Quantity = 30, UnitPrice = 70m };
            var result = DataValidator.ValidateProductUniqueness(newProduct, existing);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void ValidateProductUniqueness_SameCodeButExcluded_ShouldBeValid()
        {
            var existing = new List<Product>
            {
                new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m },
                new Product { Code = 2, Name = "Хлеб", Quantity = 200, UnitPrice = 45.00m }
            };
            var updated = new Product { Code = 1, Name = "Молоко 3.2%", Quantity = 40, UnitPrice = 95m };
            var result = DataValidator.ValidateProductUniqueness(updated, existing, excludeIndex: 0);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void ValidateSupplierUniqueness_DuplicateNumber_ShouldFail()
        {
            var existing = new List<Supplier>
            {
                new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100 }
            };
            var newSupplier = new Supplier { Number = 1, FullName = "Петров П.П.", DeliveryDays = 3, DeliveryQuantity = 50 };
            var result = DataValidator.ValidateSupplierUniqueness(newSupplier, existing);
            Assert.IsFalse(result.IsValid);
        }

        [TestMethod]
        public void ValidateSupplierUniqueness_UniqueNumber_ShouldBeValid()
        {
            var existing = new List<Supplier>
            {
                new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100 }
            };
            var newSupplier = new Supplier { Number = 2, FullName = "Петров П.П.", DeliveryDays = 3, DeliveryQuantity = 50 };
            var result = DataValidator.ValidateSupplierUniqueness(newSupplier, existing);
            Assert.IsTrue(result.IsValid);
        }

        // ---- ValidationResult ----

        [TestMethod]
        public void ValidationResult_Summary_ShouldJoinErrors()
        {
            var result = new ValidationResult();
            result.AddError("Ошибка 1");
            result.AddError("Ошибка 2");
            Assert.AreEqual($"Ошибка 1{Environment.NewLine}Ошибка 2", result.Summary);
        }

        [TestMethod]
        public void ValidationResult_EmptyResult_ShouldBeValid()
        {
            var result = new ValidationResult();
            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(0, result.Errors.Count);
            Assert.AreEqual(string.Empty, result.Summary);
        }

        // ---- DataService integration ----

        [TestMethod]
        public void DataService_ValidateAndAddProduct_ValidData_ShouldAdd()
        {
            var service = new DataService();
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m };
            var result = service.ValidateAndAddProduct(product);
            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(1, service.ProductCount());
        }

        [TestMethod]
        public void DataService_ValidateAndAddProduct_InvalidData_ShouldNotAdd()
        {
            var service = new DataService();
            var product = new Product { Code = -1, Name = "", Quantity = -5, UnitPrice = -10m };
            var result = service.ValidateAndAddProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(0, service.ProductCount());
        }

        [TestMethod]
        public void DataService_ValidateAndAddProduct_DuplicateCode_ShouldNotAdd()
        {
            var service = new DataService();
            service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m });
            var duplicate = new Product { Code = 1, Name = "Кефир", Quantity = 30, UnitPrice = 70m };
            var result = service.ValidateAndAddProduct(duplicate);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, service.ProductCount());
        }

        [TestMethod]
        public void DataService_ValidateAndUpdateProduct_ValidData_ShouldUpdate()
        {
            var service = new DataService();
            service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m });
            var updated = new Product { Code = 1, Name = "Молоко 3.2%", Quantity = 40, UnitPrice = 95m };
            var result = service.ValidateAndUpdateProduct(0, updated);
            Assert.IsTrue(result.IsValid);
            Assert.AreEqual("Молоко 3.2%", service.Products[0].Name);
        }

        [TestMethod]
        public void DataService_ValidateAndUpdateProduct_InvalidData_ShouldNotUpdate()
        {
            var service = new DataService();
            service.AddProduct(new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89.90m });
            var invalid = new Product { Code = -1, Name = "", Quantity = -5, UnitPrice = -10m };
            var result = service.ValidateAndUpdateProduct(0, invalid);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual("Молоко", service.Products[0].Name);
        }

        [TestMethod]
        public void DataService_ValidateAndAddSupplier_ValidData_ShouldAdd()
        {
            var service = new DataService();
            var supplier = new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100 };
            var result = service.ValidateAndAddSupplier(supplier);
            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(1, service.SupplierCount());
        }

        [TestMethod]
        public void DataService_ValidateAndAddSupplier_InvalidData_ShouldNotAdd()
        {
            var service = new DataService();
            var supplier = new Supplier { Number = 0, FullName = "", DeliveryDays = 0, DeliveryQuantity = -1 };
            var result = service.ValidateAndAddSupplier(supplier);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(0, service.SupplierCount());
        }

        [TestMethod]
        public void DataService_ValidateAndUpdateSupplier_DuplicateNumber_ShouldNotUpdate()
        {
            var service = new DataService();
            service.AddSupplier(new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100 });
            service.AddSupplier(new Supplier { Number = 2, FullName = "Петров П.П.", DeliveryDays = 3, DeliveryQuantity = 50 });
            var duplicate = new Supplier { Number = 1, FullName = "Сидоров С.С.", DeliveryDays = 4, DeliveryQuantity = 80 };
            var result = service.ValidateAndUpdateSupplier(1, duplicate);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual("Петров П.П.", service.Suppliers[1].FullName);
        }

        // ---- New field validations ----

        [TestMethod]
        public void ValidateProduct_NegativeUnitWeight_ShouldFail()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89m, UnitWeight = -0.5m };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Вес")));
        }

        [TestMethod]
        public void ValidateProduct_ZeroUnitWeight_ShouldBeValid()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89m, UnitWeight = 0m };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void ValidateProduct_CategoryTooLong_ShouldFail()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89m, Category = new string('К', 101) };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("100")));
        }

        [TestMethod]
        public void ValidateProduct_InvalidUnit_ShouldFail()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89m, Unit = "баррель" };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("единица измерения")));
        }

        [TestMethod]
        public void ValidateProduct_ValidUnit_ShouldBeValid()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89m, Unit = "кг" };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void ValidateProduct_NegativeMinStock_ShouldFail()
        {
            var product = new Product { Code = 1, Name = "Молоко", Quantity = 50, UnitPrice = 89m, MinStock = -5 };
            var result = DataValidator.ValidateProduct(product);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("остаток")));
        }

        [TestMethod]
        public void ValidateSupplier_PhoneTooLong_ShouldFail()
        {
            var supplier = new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100, Phone = new string('1', 31) };
            var result = DataValidator.ValidateSupplier(supplier);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Телефон")));
        }

        [TestMethod]
        public void ValidateSupplier_AddressTooLong_ShouldFail()
        {
            var supplier = new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100, Address = new string('А', 301) };
            var result = DataValidator.ValidateSupplier(supplier);
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Адрес")));
        }

        [TestMethod]
        public void ValidateSupplier_ValidPhoneAndAddress_ShouldBeValid()
        {
            var supplier = new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 100, Phone = "+7 (912) 345-67-89", Address = "г. Тюмень, ул. Ленина, 10" };
            var result = DataValidator.ValidateSupplier(supplier);
            Assert.IsTrue(result.IsValid);
        }
    }
}
