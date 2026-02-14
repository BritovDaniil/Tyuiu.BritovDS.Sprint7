using AppOptBase.Lib;

namespace AppOptBase
{
    public partial class FormMain : Form
    {
        private readonly DataService _dataService = new();
        private string _productsFilePath = string.Empty;
        private string _suppliersFilePath = string.Empty;

        public FormMain()
        {
            InitializeComponent();

            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, panelChart_OB, [true]);

            LoadSampleData();
            RefreshProductsGrid(_dataService.Products);
            RefreshSuppliersGrid(_dataService.Suppliers);
        }

        // ---- Sample data ----

        private void LoadSampleData()
        {
            _dataService.AddSupplier(new Supplier { Number = 1, FullName = "Иванов И.И.", DeliveryDays = 5, DeliveryQuantity = 200, Phone = "+7 (912) 345-67-89", Address = "г. Тюмень, ул. Ленина, 10" });
            _dataService.AddSupplier(new Supplier { Number = 2, FullName = "Петров П.П.", DeliveryDays = 3, DeliveryQuantity = 150, Phone = "+7 (922) 111-22-33", Address = "г. Екатеринбург, ул. Мира, 5" });
            _dataService.AddSupplier(new Supplier { Number = 3, FullName = "Сидоров С.С.", DeliveryDays = 7, DeliveryQuantity = 300, Phone = "+7 (950) 777-88-99", Address = "г. Курган, пр. Победы, 22" });

            _dataService.AddProduct(new Product { Code = 1, Name = "Молоко 2.5%", Quantity = 150, UnitPrice = 89.90m, Description = "Пастеризованное", Category = "Молочные", Unit = "л", UnitWeight = 1.03m, SupplierNumber = 1, MinStock = 30 });
            _dataService.AddProduct(new Product { Code = 2, Name = "Хлеб белый", Quantity = 300, UnitPrice = 45.00m, Description = "Нарезной батон", Category = "Хлебобулочные", Unit = "шт.", UnitWeight = 0.4m, SupplierNumber = 2, MinStock = 50 });
            _dataService.AddProduct(new Product { Code = 3, Name = "Масло сливочное", Quantity = 80, UnitPrice = 135.50m, Description = "82.5% жирности", Category = "Молочные", Unit = "уп.", UnitWeight = 0.2m, SupplierNumber = 1, MinStock = 20 });
            _dataService.AddProduct(new Product { Code = 4, Name = "Сахар-песок", Quantity = 500, UnitPrice = 65.00m, Description = "1 кг", Category = "Бакалея", Unit = "кг", UnitWeight = 1.0m, SupplierNumber = 3, MinStock = 100 });
            _dataService.AddProduct(new Product { Code = 5, Name = "Мука пшеничная", Quantity = 250, UnitPrice = 78.00m, Description = "Высший сорт 2 кг", Category = "Бакалея", Unit = "кг", UnitWeight = 2.0m, SupplierNumber = 3, MinStock = 60 });
        }

        // ---- Grid refresh helpers ----

        private void RefreshProductsGrid(IReadOnlyList<Product> products)
        {
            dataGridViewProducts_OB.Rows.Clear();
            foreach (var p in products)
            {
                string supplierName = _dataService.GetSupplierNameByNumber(p.SupplierNumber);
                string supplierDisplay = p.SupplierNumber > 0
                    ? $"{p.SupplierNumber} — {supplierName}"
                    : "";
                dataGridViewProducts_OB.Rows.Add(
                    p.Code, p.Name, p.Category, p.Quantity, p.Unit,
                    p.UnitPrice, p.UnitWeight, p.Description,
                    supplierDisplay, p.MinStock, p.TotalCost, p.TotalWeight);

                if (p.IsLowStock && p.MinStock > 0)
                {
                    var row = dataGridViewProducts_OB.Rows[^1];
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(180, 40, 40);
                }
            }
            UpdateStatus($"Товаров: {products.Count}");
        }

        private void RefreshSuppliersGrid(IReadOnlyList<Supplier> suppliers)
        {
            dataGridViewSuppliers_OB.Rows.Clear();
            foreach (var s in suppliers)
            {
                dataGridViewSuppliers_OB.Rows.Add(s.Number, s.FullName, s.Phone, s.Address, s.DeliveryDays, s.DeliveryQuantity);
            }
        }

        private void UpdateStatus(string text)
        {
            statusLabelInfo_OB.Text = text;
        }

        // ---- File Open / Save ----

        private void menuItemOpenProducts_OB_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Открыть файл товаров",
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _productsFilePath = dlg.FileName;
                _dataService.LoadProducts(_productsFilePath);
                RefreshProductsGrid(_dataService.Products);
                UpdateStatus($"Загружено товаров: {_dataService.ProductCount()} из {_productsFilePath}");
            }
        }

        private void menuItemSaveProducts_OB_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_productsFilePath))
            {
                using var dlg = new SaveFileDialog
                {
                    Title = "Сохранить файл товаров",
                    Filter = "CSV файлы (*.csv)|*.csv",
                    FileName = "products.csv"
                };
                if (dlg.ShowDialog() == DialogResult.OK)
                    _productsFilePath = dlg.FileName;
                else
                    return;
            }
            SyncProductsFromGrid();
            _dataService.SaveProducts(_productsFilePath);
            UpdateStatus($"Товары сохранены: {_productsFilePath}");
        }

        private void menuItemOpenSuppliers_OB_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Открыть файл поставщиков",
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _suppliersFilePath = dlg.FileName;
                _dataService.LoadSuppliers(_suppliersFilePath);
                RefreshSuppliersGrid(_dataService.Suppliers);
                UpdateStatus($"Загружено поставщиков: {_dataService.SupplierCount()} из {_suppliersFilePath}");
            }
        }

        private void menuItemSaveSuppliers_OB_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_suppliersFilePath))
            {
                using var dlg = new SaveFileDialog
                {
                    Title = "Сохранить файл поставщиков",
                    Filter = "CSV файлы (*.csv)|*.csv",
                    FileName = "suppliers.csv"
                };
                if (dlg.ShowDialog() == DialogResult.OK)
                    _suppliersFilePath = dlg.FileName;
                else
                    return;
            }
            SyncSuppliersFromGrid();
            _dataService.SaveSuppliers(_suppliersFilePath);
            UpdateStatus($"Поставщики сохранены: {_suppliersFilePath}");
        }

        // ---- Sync grid edits back to DataService ----

        private void SyncProductsFromGrid()
        {
            var count = _dataService.Products.Count;
            for (int i = count - 1; i >= 0; i--)
                _dataService.RemoveProduct(i);

            foreach (DataGridViewRow row in dataGridViewProducts_OB.Rows)
            {
                if (row.IsNewRow) continue;
                try
                {
                    string supplierCell = row.Cells["ColSupplierNumber_OB"].Value?.ToString() ?? "";
                    int supplierNum = 0;
                    if (!string.IsNullOrEmpty(supplierCell))
                    {
                        var dashIdx = supplierCell.IndexOf('—');
                        var numPart = dashIdx >= 0 ? supplierCell[..dashIdx].Trim() : supplierCell.Trim();
                        int.TryParse(numPart, out supplierNum);
                    }

                    _dataService.AddProduct(new Product
                    {
                        Code = Convert.ToInt32(row.Cells["ColCode_OB"].Value ?? 0),
                        Name = row.Cells["ColName_OB"].Value?.ToString() ?? string.Empty,
                        Category = row.Cells["ColCategory_OB"].Value?.ToString() ?? string.Empty,
                        Quantity = Convert.ToInt32(row.Cells["ColQuantity_OB"].Value ?? 0),
                        Unit = row.Cells["ColUnit_OB"].Value?.ToString() ?? "шт.",
                        UnitPrice = Convert.ToDecimal(row.Cells["ColUnitPrice_OB"].Value ?? 0m),
                        UnitWeight = Convert.ToDecimal(row.Cells["ColUnitWeight_OB"].Value ?? 0m),
                        Description = row.Cells["ColDescription_OB"].Value?.ToString() ?? string.Empty,
                        SupplierNumber = supplierNum,
                        MinStock = Convert.ToInt32(row.Cells["ColMinStock_OB"].Value ?? 0)
                    });
                }
                catch { }
            }
        }

        private void SyncSuppliersFromGrid()
        {
            var count = _dataService.Suppliers.Count;
            for (int i = count - 1; i >= 0; i--)
                _dataService.RemoveSupplier(i);

            foreach (DataGridViewRow row in dataGridViewSuppliers_OB.Rows)
            {
                if (row.IsNewRow) continue;
                try
                {
                    _dataService.AddSupplier(new Supplier
                    {
                        Number = Convert.ToInt32(row.Cells["ColSupNumber_OB"].Value ?? 0),
                        FullName = row.Cells["ColSupFullName_OB"].Value?.ToString() ?? string.Empty,
                        Phone = row.Cells["ColSupPhone_OB"].Value?.ToString() ?? string.Empty,
                        Address = row.Cells["ColSupAddress_OB"].Value?.ToString() ?? string.Empty,
                        DeliveryDays = Convert.ToInt32(row.Cells["ColSupDeliveryDays_OB"].Value ?? 0),
                        DeliveryQuantity = Convert.ToInt32(row.Cells["ColSupDeliveryQty_OB"].Value ?? 0)
                    });
                }
                catch { }
            }
        }

        // ---- Add / Delete rows ----

        private void buttonAddRow_OB_Click(object? sender, EventArgs e)
        {
            if (tabControlMain_OB.SelectedTab == tabPageProducts_OB)
                AddProduct();
            else if (tabControlMain_OB.SelectedTab == tabPageSuppliers_OB)
                AddSupplier();
        }

        private void buttonDeleteRow_OB_Click(object? sender, EventArgs e)
        {
            if (tabControlMain_OB.SelectedTab == tabPageProducts_OB)
                DeleteProduct();
            else if (tabControlMain_OB.SelectedTab == tabPageSuppliers_OB)
                DeleteSupplier();
        }

        private void menuItemAddProduct_OB_Click(object? sender, EventArgs e)
        {
            tabControlMain_OB.SelectedTab = tabPageProducts_OB;
            AddProduct();
        }

        private void menuItemDeleteProduct_OB_Click(object? sender, EventArgs e)
        {
            tabControlMain_OB.SelectedTab = tabPageProducts_OB;
            DeleteProduct();
        }

        private void menuItemAddSupplier_OB_Click(object? sender, EventArgs e)
        {
            tabControlMain_OB.SelectedTab = tabPageSuppliers_OB;
            AddSupplier();
        }

        private void menuItemDeleteSupplier_OB_Click(object? sender, EventArgs e)
        {
            tabControlMain_OB.SelectedTab = tabPageSuppliers_OB;
            DeleteSupplier();
        }

        private void AddProduct()
        {
            int nextCode = _dataService.Products.Count > 0 ? _dataService.Products.Max(p => p.Code) + 1 : 1;
            var product = new Product { Code = nextCode, Name = "Новый товар", Quantity = 0, UnitPrice = 0, Description = "", Category = "", Unit = "шт.", UnitWeight = 0, SupplierNumber = 0, MinStock = 0 };
            var result = _dataService.ValidateAndAddProduct(product);
            if (!result.IsValid)
            {
                MessageBox.Show(result.Summary, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RefreshProductsGrid(_dataService.Products);
            UpdateStatus($"Добавлен товар с кодом {nextCode}");
        }

        private void DeleteProduct()
        {
            if (dataGridViewProducts_OB.CurrentRow != null && !dataGridViewProducts_OB.CurrentRow.IsNewRow)
            {
                int idx = dataGridViewProducts_OB.CurrentRow.Index;
                if (idx >= 0 && idx < _dataService.Products.Count)
                {
                    string name = _dataService.Products[idx].Name;
                    _dataService.RemoveProduct(idx);
                    RefreshProductsGrid(_dataService.Products);
                    UpdateStatus($"Удалён товар: {name}");
                }
            }
        }

        private void AddSupplier()
        {
            int nextNum = _dataService.Suppliers.Count > 0 ? _dataService.Suppliers.Max(s => s.Number) + 1 : 1;
            var supplier = new Supplier { Number = nextNum, FullName = "Новый поставщик", DeliveryDays = 1, DeliveryQuantity = 0, Phone = "", Address = "" };
            var result = _dataService.ValidateAndAddSupplier(supplier);
            if (!result.IsValid)
            {
                MessageBox.Show(result.Summary, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RefreshSuppliersGrid(_dataService.Suppliers);
            UpdateStatus($"Добавлен поставщик №{nextNum}");
        }

        private void DeleteSupplier()
        {
            if (dataGridViewSuppliers_OB.CurrentRow != null && !dataGridViewSuppliers_OB.CurrentRow.IsNewRow)
            {
                int idx = dataGridViewSuppliers_OB.CurrentRow.Index;
                if (idx >= 0 && idx < _dataService.Suppliers.Count)
                {
                    string name = _dataService.Suppliers[idx].FullName;
                    _dataService.RemoveSupplier(idx);
                    RefreshSuppliersGrid(_dataService.Suppliers);
                    UpdateStatus($"Удалён поставщик: {name}");
                }
            }
        }

        // ---- Inline edit ----

        private void dataGridViewProducts_OB_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _dataService.Products.Count) return;
            var row = dataGridViewProducts_OB.Rows[e.RowIndex];

            string supplierCell = row.Cells["ColSupplierNumber_OB"].Value?.ToString() ?? "";
            int supplierNum = 0;
            if (!string.IsNullOrEmpty(supplierCell))
            {
                var dashIdx = supplierCell.IndexOf('—');
                var numPart = dashIdx >= 0 ? supplierCell[..dashIdx].Trim() : supplierCell.Trim();
                int.TryParse(numPart, out supplierNum);
            }

            var updated = new Product
            {
                Code = Convert.ToInt32(row.Cells["ColCode_OB"].Value ?? 0),
                Name = row.Cells["ColName_OB"].Value?.ToString() ?? string.Empty,
                Category = row.Cells["ColCategory_OB"].Value?.ToString() ?? string.Empty,
                Quantity = Convert.ToInt32(row.Cells["ColQuantity_OB"].Value ?? 0),
                Unit = row.Cells["ColUnit_OB"].Value?.ToString() ?? "шт.",
                UnitPrice = Convert.ToDecimal(row.Cells["ColUnitPrice_OB"].Value ?? 0m),
                UnitWeight = Convert.ToDecimal(row.Cells["ColUnitWeight_OB"].Value ?? 0m),
                Description = row.Cells["ColDescription_OB"].Value?.ToString() ?? string.Empty,
                SupplierNumber = supplierNum,
                MinStock = Convert.ToInt32(row.Cells["ColMinStock_OB"].Value ?? 0)
            };
            var result = _dataService.ValidateAndUpdateProduct(e.RowIndex, updated);
            if (!result.IsValid)
            {
                MessageBox.Show(result.Summary, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshProductsGrid(_dataService.Products);
                return;
            }
            row.Cells["ColTotalCost_OB"].Value = updated.TotalCost;
            row.Cells["ColTotalWeight_OB"].Value = updated.TotalWeight;

            if (updated.IsLowStock && updated.MinStock > 0)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(180, 40, 40);
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.Empty;
                row.DefaultCellStyle.ForeColor = Color.Empty;
            }
        }

        private void dataGridViewSuppliers_OB_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _dataService.Suppliers.Count) return;
            var row = dataGridViewSuppliers_OB.Rows[e.RowIndex];
            var updated = new Supplier
            {
                Number = Convert.ToInt32(row.Cells["ColSupNumber_OB"].Value ?? 0),
                FullName = row.Cells["ColSupFullName_OB"].Value?.ToString() ?? string.Empty,
                Phone = row.Cells["ColSupPhone_OB"].Value?.ToString() ?? string.Empty,
                Address = row.Cells["ColSupAddress_OB"].Value?.ToString() ?? string.Empty,
                DeliveryDays = Convert.ToInt32(row.Cells["ColSupDeliveryDays_OB"].Value ?? 0),
                DeliveryQuantity = Convert.ToInt32(row.Cells["ColSupDeliveryQty_OB"].Value ?? 0)
            };
            var result = _dataService.ValidateAndUpdateSupplier(e.RowIndex, updated);
            if (!result.IsValid)
            {
                MessageBox.Show(result.Summary, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshSuppliersGrid(_dataService.Suppliers);
                return;
            }
        }

        // ---- Search ----

        private void buttonExecuteSearch_OB_Click(object? sender, EventArgs e)
        {
            string query = textBoxSearch_OB.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                RefreshProductsGrid(_dataService.Products);
                RefreshSuppliersGrid(_dataService.Suppliers);
                return;
            }

            if (tabControlMain_OB.SelectedTab == tabPageProducts_OB)
            {
                var results = _dataService.SearchProducts(query);
                RefreshProductsGrid(results);
                UpdateStatus($"Найдено товаров: {results.Count}");
            }
            else if (tabControlMain_OB.SelectedTab == tabPageSuppliers_OB)
            {
                var results = _dataService.SearchSuppliers(query);
                RefreshSuppliersGrid(results);
                UpdateStatus($"Найдено поставщиков: {results.Count}");
            }
        }

        private void buttonResetFilter_OB_Click(object? sender, EventArgs e)
        {
            textBoxSearch_OB.Clear();
            RefreshProductsGrid(_dataService.Products);
            RefreshSuppliersGrid(_dataService.Suppliers);
            UpdateStatus("Фильтр сброшен");
        }

        // ---- Sort ----

        private void buttonSortAscending_OB_Click(object? sender, EventArgs e)
        {
            ApplySort(true);
        }

        private void buttonSortDescending_OB_Click(object? sender, EventArgs e)
        {
            ApplySort(false);
        }

        private static readonly Dictionary<string, string> _sortFieldMap = new()
        {
            ["Код"] = "code",
            ["Название"] = "name",
            ["Категория"] = "category",
            ["Количество"] = "quantity",
            ["Цена за ед."] = "unitprice",
            ["Вес ед."] = "unitweight",
            ["Общая стоимость"] = "totalcost",
            ["№ поставщика"] = "suppliernumber"
        };

        private static readonly Dictionary<string, string> _sortFieldMapSupplier = new()
        {
            ["Код"] = "number",
            ["Название"] = "fullname",
            ["Категория"] = "number",
            ["Количество"] = "deliveryquantity",
            ["Цена за ед."] = "number",
            ["Вес ед."] = "number",
            ["Общая стоимость"] = "number",
            ["№ поставщика"] = "number"
        };

        private void ApplySort(bool ascending)
        {
            string displayField = comboBoxSortField_OB.SelectedItem?.ToString() ?? "Код";
            if (tabControlMain_OB.SelectedTab == tabPageProducts_OB)
            {
                string field = _sortFieldMap.GetValueOrDefault(displayField, "code");
                var sorted = _dataService.SortProducts(field, ascending);
                RefreshProductsGrid(sorted);
            }
            else if (tabControlMain_OB.SelectedTab == tabPageSuppliers_OB)
            {
                string supField = _sortFieldMapSupplier.GetValueOrDefault(displayField, "number");
                var sorted = _dataService.SortSuppliers(supField, ascending);
                RefreshSuppliersGrid(sorted);
            }
            UpdateStatus($"Сортировка: {displayField} {(ascending ? "▲" : "▼")}");
        }

        // ---- Tab change ----

        private void tabControlMain_OB_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabControlMain_OB.SelectedTab == tabPageStatistics_OB)
            {
                SyncProductsFromGrid();
                SyncSuppliersFromGrid();
                RefreshStatistics();
            }
            else if (tabControlMain_OB.SelectedTab == tabPageChart_OB)
            {
                SyncProductsFromGrid();
                RefreshChart();
            }
        }

        // ---- Statistics ----

        private void RefreshStatistics()
        {
            var lines = new List<string>
            {
                "",
                "  ╔═══════════════════════════════════════════════╗",
                "  ║         СТАТИСТИКА ПО ТОВАРАМ                 ║",
                "  ╚═══════════════════════════════════════════════╝",
                "",
                $"    Количество наименований:  {_dataService.ProductCount()}",
                $"    Количество категорий:     {_dataService.CategoryCount()}",
                $"    Общее количество единиц:  {_dataService.ProductTotalQuantity()}",
                $"    Общая стоимость склада:   {_dataService.ProductTotalValue():N2} руб.",
                $"    Общий вес на складе:      {_dataService.ProductTotalWeight():N2} кг",
                $"    Средняя цена за единицу:  {_dataService.ProductAveragePrice():N2} руб.",
                $"    Средний вес единицы:      {_dataService.ProductAverageWeight():N2} кг",
                $"    Минимальная цена:         {_dataService.ProductMinPrice():N2} руб.",
                $"    Максимальная цена:        {_dataService.ProductMaxPrice():N2} руб.",
                "",
                "  ╔═══════════════════════════════════════════════╗",
                "  ║       СТАТИСТИКА ПО ПОСТАВЩИКАМ               ║",
                "  ╚═══════════════════════════════════════════════╝",
                "",
                $"    Количество поставщиков:   {_dataService.SupplierCount()}",
                $"    Средний срок поставки:    {_dataService.SupplierAverageDeliveryDays():N1} дн.",
                $"    Всего товаров в поставках:{_dataService.SupplierTotalDeliveryQuantity()}",
            };

            var lowStock = _dataService.GetLowStockProducts();
            if (lowStock.Count > 0)
            {
                lines.Add("");
                lines.Add("  ╔═══════════════════════════════════════════════╗");
                lines.Add("  ║    ⚠ ТОВАРЫ С НИЗКИМ ОСТАТКОМ                ║");
                lines.Add("  ╚═══════════════════════════════════════════════╝");
                lines.Add("");
                foreach (var p in lowStock)
                {
                    lines.Add($"    ⚠ {p.Name,-25} остаток: {p.Quantity,5} (мин: {p.MinStock})");
                }
            }

            var categories = _dataService.GetDistinctCategories();
            if (categories.Count > 0)
            {
                lines.Add("");
                lines.Add("  ╔═══════════════════════════════════════════════╗");
                lines.Add("  ║       ТОВАРЫ ПО КАТЕГОРИЯМ                   ║");
                lines.Add("  ╚═══════════════════════════════════════════════╝");
                lines.Add("");
                foreach (var cat in categories)
                {
                    var catProducts = _dataService.GetProductsByCategory(cat);
                    decimal catTotal = catProducts.Sum(p => p.TotalCost);
                    lines.Add($"    ▸ {cat,-20} {catProducts.Count,3} наим.  {catTotal,12:N2} руб.");
                }
            }

            if (_dataService.Products.Count > 0)
            {
                lines.Add("");
                lines.Add("  ╔═══════════════════════════════════════════════╗");
                lines.Add("  ║       СТОИМОСТЬ ПО ТОВАРАМ                   ║");
                lines.Add("  ╚═══════════════════════════════════════════════╝");
                lines.Add("");
                foreach (var p in _dataService.Products)
                {
                    string supplierName = _dataService.GetSupplierNameByNumber(p.SupplierNumber);
                    string supplierInfo = !string.IsNullOrEmpty(supplierName) ? $" [{supplierName}]" : "";
                    lines.Add($"    ● {p.Name,-25} {p.TotalCost,12:N2} руб.  {p.TotalWeight,8:N2} кг{supplierInfo}");
                }
                lines.Add("");
                lines.Add($"    {'─',0}────────────────────────────────────────");
                lines.Add($"    ИТОГО:{"",-21} {_dataService.ProductTotalValue(),12:N2} руб.  {_dataService.ProductTotalWeight(),8:N2} кг");
            }

            textBoxStatistics_OB.Text = string.Join(Environment.NewLine, lines);
        }

        // ---- Chart (histogram via GDI+) ----

        private void RefreshChart()
        {
            panelChart_OB.Invalidate();
        }

        private void panelChart_OB_Resize(object? sender, EventArgs e)
        {
            panelChart_OB.Invalidate();
        }

        private void comboBoxChartMetric_OB_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshChart();
        }

        private (Func<Product, decimal> getValue, string title, string unit) GetChartMetric()
        {
            int idx = comboBoxChartMetric_OB.SelectedIndex;
            return idx switch
            {
                1 => (p => p.Quantity, "Количество товаров на складе", "шт."),
                2 => (p => p.UnitPrice, "Цена за единицу товара", "руб."),
                3 => (p => p.TotalWeight, "Общий вес товаров на складе", "кг"),
                _ => (p => p.TotalCost, "Общая стоимость товаров на складе", "руб.")
            };
        }

        private void menuItemExit_OB_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void menuItemShowProducts_OB_Click(object? sender, EventArgs e)
        {
            tabControlMain_OB.SelectedTab = tabPageProducts_OB;
        }

        private void menuItemShowSuppliers_OB_Click(object? sender, EventArgs e)
        {
            tabControlMain_OB.SelectedTab = tabPageSuppliers_OB;
        }

        private void menuItemShowChart_OB_Click(object? sender, EventArgs e)
        {
            tabControlMain_OB.SelectedTab = tabPageChart_OB;
        }

        private void buttonShowChart_OB_Click(object? sender, EventArgs e)
        {
            tabControlMain_OB.SelectedTab = tabPageChart_OB;
            RefreshChart();
        }

        private void panelChart_OB_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.FromArgb(252, 253, 255));

            var products = _dataService.Products;
            if (products.Count == 0)
            {
                using var emptyFont = new Font("Segoe UI", 14, FontStyle.Italic);
                var emptyText = "Нет данных для отображения";
                var emptySize = g.MeasureString(emptyText, emptyFont);
                g.DrawString(emptyText, emptyFont, Brushes.LightGray,
                    panelChart_OB.Width / 2 - emptySize.Width / 2,
                    panelChart_OB.Height / 2 - emptySize.Height / 2);
                return;
            }

            var (getValue, chartTitle, unitLabel) = GetChartMetric();

            int padding = 70;
            int chartWidth = panelChart_OB.Width - padding * 2;
            int chartHeight = panelChart_OB.Height - padding * 2 - 40;

            if (chartWidth < 50 || chartHeight < 50) return;

            decimal maxVal = products.Max(getValue);
            if (maxVal == 0) maxVal = 1;

            int barWidth = Math.Max(30, Math.Min(80, chartWidth / products.Count - 15));
            int gap = 12;
            int totalBarsWidth = products.Count * (barWidth + gap) - gap;
            int startX = padding + (chartWidth - totalBarsWidth) / 2;

            using var titleFont = new Font("Segoe UI", 13, FontStyle.Bold);
            var titleSize = g.MeasureString(chartTitle, titleFont);
            g.DrawString(chartTitle, titleFont, new SolidBrush(Color.FromArgb(40, 80, 120)),
                panelChart_OB.Width / 2 - titleSize.Width / 2, 8);

            using var axisPen = new Pen(Color.FromArgb(150, 170, 190), 2);
            g.DrawLine(axisPen, padding, padding + 25, padding, padding + chartHeight + 25);
            g.DrawLine(axisPen, padding, padding + chartHeight + 25, padding + chartWidth, padding + chartHeight + 25);

            using var labelFont = new Font("Segoe UI", 8);
            for (int i = 0; i <= 5; i++)
            {
                decimal val = maxVal * i / 5;
                int y = padding + 25 + chartHeight - (int)(chartHeight * i / 5.0);
                g.DrawString(val.ToString("N0"), labelFont, Brushes.Gray, 2, y - 7);
                using var gridPen = new Pen(Color.FromArgb(60, 180, 200, 220), 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
                if (i > 0)
                    g.DrawLine(gridPen, padding + 1, y, padding + chartWidth, y);
            }

            Color[] barColors = {
                Color.FromArgb(70, 130, 195), Color.FromArgb(220, 100, 80),
                Color.FromArgb(80, 170, 110), Color.FromArgb(230, 175, 60),
                Color.FromArgb(150, 100, 180), Color.FromArgb(60, 180, 180),
                Color.FromArgb(200, 120, 160), Color.FromArgb(100, 160, 70),
                Color.FromArgb(220, 140, 90), Color.FromArgb(110, 130, 200)
            };

            for (int i = 0; i < products.Count; i++)
            {
                decimal value = getValue(products[i]);
                int barHeight = Math.Max(2, (int)(chartHeight * (double)(value / maxVal)));
                int x = startX + i * (barWidth + gap);
                int y = padding + 25 + chartHeight - barHeight;

                var barRect = new Rectangle(x, y, barWidth, barHeight);
                var baseColor = barColors[i % barColors.Length];
                var lightColor = Color.FromArgb(
                    Math.Min(255, baseColor.R + 60),
                    Math.Min(255, baseColor.G + 60),
                    Math.Min(255, baseColor.B + 60));

                using var shadowBrush = new SolidBrush(Color.FromArgb(30, 0, 0, 0));
                g.FillRectangle(shadowBrush, x + 3, y + 3, barWidth, barHeight);

                using var gradBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    barRect, lightColor, baseColor, System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                g.FillRectangle(gradBrush, barRect);

                using var borderPen = new Pen(Color.FromArgb(80, baseColor.R / 2, baseColor.G / 2, baseColor.B / 2), 1);
                g.DrawRectangle(borderPen, barRect);

                string valText = value.ToString("N0") + " " + unitLabel;
                using var valFont = new Font("Segoe UI Semibold", 8);
                var valSize = g.MeasureString(valText, valFont);
                g.DrawString(valText, valFont, new SolidBrush(Color.FromArgb(50, 50, 50)),
                    x + barWidth / 2 - valSize.Width / 2, y - valSize.Height - 4);

                using var nameFont = new Font("Segoe UI", 8);
                var nameSize = g.MeasureString(products[i].Name, nameFont);
                g.DrawString(products[i].Name, nameFont, new SolidBrush(Color.FromArgb(60, 60, 60)),
                    x + barWidth / 2 - nameSize.Width / 2, padding + chartHeight + 30);
            }
        }

        // ---- Help ----

        private void menuItemAbout_OB_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Приложение: Оптовая база\n" +
                "Версия: 1.0\n" +
                "Вариант: 5\n\n" +
                "Управление товарами и поставщиками.\n" +
                "Данные хранятся в формате CSV.\n\n" +
                "Разработано в рамках Спринт 7.",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void menuItemUserGuide_OB_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ\n" +
                "══════════════════════════\n\n" +
                "1. ТОВАРЫ (вкладка «Товары»):\n" +
                "   • Добавить — кнопка «Добавить» на панели\n" +
                "     или меню Правка → Добавить товар\n" +
                "   • Редактировать — двойной клик по ячейке\n" +
                "   • Удалить — выберите строку, нажмите «Удалить»\n" +
                "     или меню Правка → Удалить товар\n\n" +
                "2. ПОСТАВЩИКИ (вкладка «Поставщики»):\n" +
                "   • Аналогичные действия через меню или панель\n\n" +
                "3. ПОИСК: введите текст в поле «Поиск» и нажмите «Найти»\n" +
                "   • «Сброс» — показать все записи\n\n" +
                "4. СОРТИРОВКА: выберите поле в выпадающем списке,\n" +
                "   нажмите ▲ (по возрастанию) или ▼ (по убыванию)\n\n" +
                "5. ФАЙЛЫ: Файл → Открыть/Сохранить (формат CSV)\n\n" +
                "6. СТАТИСТИКА: вкладка «Статистика» —\n" +
                "   количество, сумма, среднее, мин., макс.\n\n" +
                "7. ДИАГРАММА: вкладка «Диаграмма» —\n" +
                "   гистограмма по выбранному критерию\n" +
                "   (стоимость, количество, цена за единицу)",
                "Руководство пользователя",
                MessageBoxButtons.OK,
                MessageBoxIcon.Question);
        }
    }
}
