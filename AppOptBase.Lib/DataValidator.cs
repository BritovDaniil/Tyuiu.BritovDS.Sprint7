namespace AppOptBase.Lib
{
    public static class DataValidator
    {
        private static readonly string[] ValidUnits = ["шт.", "кг", "л", "уп.", "г", "мл"];

        public static ValidationResult ValidateProduct(Product product)
        {
            var result = new ValidationResult();

            if (product.Code <= 0)
                result.AddError("Код товара должен быть положительным числом.");

            if (string.IsNullOrWhiteSpace(product.Name))
                result.AddError("Название товара не может быть пустым.");
            else if (product.Name.Length > 200)
                result.AddError("Название товара не может превышать 200 символов.");

            if (product.Quantity < 0)
                result.AddError("Количество товара не может быть отрицательным.");

            if (product.UnitPrice < 0)
                result.AddError("Цена за единицу не может быть отрицательной.");

            if (product.Description.Length > 500)
                result.AddError("Описание товара не может превышать 500 символов.");

            if (product.UnitWeight < 0)
                result.AddError("Вес единицы товара не может быть отрицательным.");

            if (product.Category.Length > 100)
                result.AddError("Категория товара не может превышать 100 символов.");

            if (!string.IsNullOrEmpty(product.Unit) && !ValidUnits.Contains(product.Unit))
                result.AddError($"Недопустимая единица измерения. Допустимые: {string.Join(", ", ValidUnits)}.");

            if (product.MinStock < 0)
                result.AddError("Минимальный остаток не может быть отрицательным.");

            return result;
        }

        public static ValidationResult ValidateSupplier(Supplier supplier)
        {
            var result = new ValidationResult();

            if (supplier.Number <= 0)
                result.AddError("Номер поставщика должен быть положительным числом.");

            if (string.IsNullOrWhiteSpace(supplier.FullName))
                result.AddError("ФИО поставщика не может быть пустым.");
            else if (supplier.FullName.Length > 150)
                result.AddError("ФИО поставщика не может превышать 150 символов.");

            if (supplier.DeliveryDays <= 0)
                result.AddError("Срок поставки должен быть положительным числом дней.");

            if (supplier.DeliveryQuantity < 0)
                result.AddError("Количество в поставке не может быть отрицательным.");

            if (supplier.Phone.Length > 30)
                result.AddError("Телефон поставщика не может превышать 30 символов.");

            if (supplier.Address.Length > 300)
                result.AddError("Адрес поставщика не может превышать 300 символов.");

            return result;
        }

        public static ValidationResult ValidateProductUniqueness(Product product, IReadOnlyList<Product> existing, int? excludeIndex = null)
        {
            var result = new ValidationResult();

            for (int i = 0; i < existing.Count; i++)
            {
                if (excludeIndex.HasValue && i == excludeIndex.Value)
                    continue;

                if (existing[i].Code == product.Code)
                {
                    result.AddError($"Товар с кодом {product.Code} уже существует.");
                    break;
                }
            }

            return result;
        }

        public static ValidationResult ValidateSupplierUniqueness(Supplier supplier, IReadOnlyList<Supplier> existing, int? excludeIndex = null)
        {
            var result = new ValidationResult();

            for (int i = 0; i < existing.Count; i++)
            {
                if (excludeIndex.HasValue && i == excludeIndex.Value)
                    continue;

                if (existing[i].Number == supplier.Number)
                {
                    result.AddError($"Поставщик с номером {supplier.Number} уже существует.");
                    break;
                }
            }

            return result;
        }
    }
}
