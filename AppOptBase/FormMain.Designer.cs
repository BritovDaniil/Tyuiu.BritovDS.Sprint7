namespace AppOptBase
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTipMain_OB = new ToolTip(components);
            labelSearch_OB = new Label();
            textBoxSearch_OB = new TextBox();
            buttonExecuteSearch_OB = new Button();
            buttonResetFilter_OB = new Button();
            comboBoxSortField_OB = new ComboBox();
            buttonSortAscending_OB = new Button();
            buttonSortDescending_OB = new Button();
            menuStripMain_OB = new MenuStrip();
            menuItemFile_OB = new ToolStripMenuItem();
            menuItemOpenProducts_OB = new ToolStripMenuItem();
            menuItemSaveProducts_OB = new ToolStripMenuItem();
            menuItemOpenSuppliers_OB = new ToolStripMenuItem();
            menuItemSaveSuppliers_OB = new ToolStripMenuItem();
            menuItemSeparator1_OB = new ToolStripSeparator();
            menuItemExit_OB = new ToolStripMenuItem();
            menuItemEdit_OB = new ToolStripMenuItem();
            menuItemAddProduct_OB = new ToolStripMenuItem();
            menuItemDeleteProduct_OB = new ToolStripMenuItem();
            menuItemAddSupplier_OB = new ToolStripMenuItem();
            menuItemDeleteSupplier_OB = new ToolStripMenuItem();
            menuItemView_OB = new ToolStripMenuItem();
            menuItemShowProducts_OB = new ToolStripMenuItem();
            menuItemShowSuppliers_OB = new ToolStripMenuItem();
            menuItemShowChart_OB = new ToolStripMenuItem();
            menuItemHelp_OB = new ToolStripMenuItem();
            menuItemUserGuide_OB = new ToolStripMenuItem();
            menuItemAbout_OB = new ToolStripMenuItem();
            toolStripMain_OB = new ToolStrip();
            buttonOpenFile_OB = new ToolStripButton();
            buttonSaveFile_OB = new ToolStripButton();
            buttonAddRow_OB = new ToolStripButton();
            buttonDeleteRow_OB = new ToolStripButton();
            buttonSearchData_OB = new ToolStripButton();
            buttonShowChart_OB = new ToolStripButton();
            tabControlMain_OB = new TabControl();
            tabPageProducts_OB = new TabPage();
            dataGridViewProducts_OB = new DataGridView();
            tabPageSuppliers_OB = new TabPage();
            dataGridViewSuppliers_OB = new DataGridView();
            tabPageStatistics_OB = new TabPage();
            textBoxStatistics_OB = new TextBox();
            tabPageChart_OB = new TabPage();
            panelChart_OB = new Panel();
            panelChartFilter_OB = new Panel();
            labelChartFilter_OB = new Label();
            comboBoxChartMetric_OB = new ComboBox();
            ColCode_OB = new DataGridViewTextBoxColumn();
            ColName_OB = new DataGridViewTextBoxColumn();
            ColCategory_OB = new DataGridViewTextBoxColumn();
            ColQuantity_OB = new DataGridViewTextBoxColumn();
            ColUnit_OB = new DataGridViewTextBoxColumn();
            ColUnitPrice_OB = new DataGridViewTextBoxColumn();
            ColUnitWeight_OB = new DataGridViewTextBoxColumn();
            ColDescription_OB = new DataGridViewTextBoxColumn();
            ColSupplierNumber_OB = new DataGridViewTextBoxColumn();
            ColMinStock_OB = new DataGridViewTextBoxColumn();
            ColTotalCost_OB = new DataGridViewTextBoxColumn();
            ColTotalWeight_OB = new DataGridViewTextBoxColumn();
            ColSupNumber_OB = new DataGridViewTextBoxColumn();
            ColSupFullName_OB = new DataGridViewTextBoxColumn();
            ColSupPhone_OB = new DataGridViewTextBoxColumn();
            ColSupAddress_OB = new DataGridViewTextBoxColumn();
            ColSupDeliveryDays_OB = new DataGridViewTextBoxColumn();
            ColSupDeliveryQty_OB = new DataGridViewTextBoxColumn();
            panelSearch_OB = new Panel();
            labelSort_OB = new Label();
            statusStripMain_OB = new StatusStrip();
            statusLabelInfo_OB = new ToolStripStatusLabel();
            menuStripMain_OB.SuspendLayout();
            toolStripMain_OB.SuspendLayout();
            tabControlMain_OB.SuspendLayout();
            tabPageProducts_OB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts_OB).BeginInit();
            tabPageSuppliers_OB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSuppliers_OB).BeginInit();
            tabPageStatistics_OB.SuspendLayout();
            tabPageChart_OB.SuspendLayout();
            panelSearch_OB.SuspendLayout();
            statusStripMain_OB.SuspendLayout();
            SuspendLayout();
            // 
            // labelSearch_OB
            // 
            labelSearch_OB.AutoSize = true;
            labelSearch_OB.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            labelSearch_OB.ForeColor = Color.FromArgb(40, 80, 120);
            labelSearch_OB.Location = new Point(8, 12);
            labelSearch_OB.Name = "labelSearch_OB";
            labelSearch_OB.Size = new Size(45, 15);
            labelSearch_OB.TabIndex = 0;
            labelSearch_OB.Text = "Поиск:";
            toolTipMain_OB.SetToolTip(labelSearch_OB, "Введите текст для поиска");
            // 
            // textBoxSearch_OB
            // 
            textBoxSearch_OB.Location = new Point(60, 8);
            textBoxSearch_OB.Name = "textBoxSearch_OB";
            textBoxSearch_OB.Size = new Size(200, 23);
            textBoxSearch_OB.TabIndex = 1;
            toolTipMain_OB.SetToolTip(textBoxSearch_OB, "Текст для поиска по товарам/поставщикам");
            // 
            // buttonExecuteSearch_OB
            // 
            buttonExecuteSearch_OB.BackColor = Color.FromArgb(50, 100, 150);
            buttonExecuteSearch_OB.FlatStyle = FlatStyle.Flat;
            buttonExecuteSearch_OB.FlatAppearance.BorderSize = 0;
            buttonExecuteSearch_OB.ForeColor = Color.White;
            buttonExecuteSearch_OB.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            buttonExecuteSearch_OB.Location = new Point(270, 7);
            buttonExecuteSearch_OB.Name = "buttonExecuteSearch_OB";
            buttonExecuteSearch_OB.Size = new Size(70, 26);
            buttonExecuteSearch_OB.TabIndex = 2;
            buttonExecuteSearch_OB.Text = "Найти";
            buttonExecuteSearch_OB.Cursor = Cursors.Hand;
            toolTipMain_OB.SetToolTip(buttonExecuteSearch_OB, "Выполнить поиск");
            buttonExecuteSearch_OB.Click += buttonExecuteSearch_OB_Click;
            // 
            // buttonResetFilter_OB
            // 
            buttonResetFilter_OB.BackColor = Color.FromArgb(180, 80, 60);
            buttonResetFilter_OB.FlatStyle = FlatStyle.Flat;
            buttonResetFilter_OB.FlatAppearance.BorderSize = 0;
            buttonResetFilter_OB.ForeColor = Color.White;
            buttonResetFilter_OB.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            buttonResetFilter_OB.Location = new Point(345, 7);
            buttonResetFilter_OB.Name = "buttonResetFilter_OB";
            buttonResetFilter_OB.Size = new Size(70, 26);
            buttonResetFilter_OB.TabIndex = 3;
            buttonResetFilter_OB.Text = "Сброс";
            buttonResetFilter_OB.Cursor = Cursors.Hand;
            toolTipMain_OB.SetToolTip(buttonResetFilter_OB, "Сбросить фильтр и показать все данные");
            buttonResetFilter_OB.Click += buttonResetFilter_OB_Click;
            // 
            // labelSort_OB
            // 
            labelSort_OB.AutoSize = true;
            labelSort_OB.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            labelSort_OB.ForeColor = Color.FromArgb(40, 80, 120);
            labelSort_OB.Location = new Point(425, 12);
            labelSort_OB.Name = "labelSort_OB";
            labelSort_OB.Size = new Size(80, 15);
            labelSort_OB.TabIndex = 7;
            labelSort_OB.Text = "Сортировка:";
            // 
            // comboBoxSortField_OB
            // 
            comboBoxSortField_OB.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortField_OB.Items.AddRange(new object[] { "Код", "Название", "Категория", "Количество", "Цена за ед.", "Вес ед.", "Общая стоимость", "№ поставщика" });
            comboBoxSortField_OB.Location = new Point(510, 8);
            comboBoxSortField_OB.Name = "comboBoxSortField_OB";
            comboBoxSortField_OB.Size = new Size(140, 23);
            comboBoxSortField_OB.TabIndex = 4;
            comboBoxSortField_OB.SelectedIndex = 0;
            toolTipMain_OB.SetToolTip(comboBoxSortField_OB, "Выберите поле для сортировки");
            // 
            // buttonSortAscending_OB
            // 
            buttonSortAscending_OB.BackColor = Color.FromArgb(70, 140, 100);
            buttonSortAscending_OB.FlatStyle = FlatStyle.Flat;
            buttonSortAscending_OB.FlatAppearance.BorderSize = 0;
            buttonSortAscending_OB.ForeColor = Color.White;
            buttonSortAscending_OB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonSortAscending_OB.Location = new Point(660, 7);
            buttonSortAscending_OB.Name = "buttonSortAscending_OB";
            buttonSortAscending_OB.Size = new Size(35, 26);
            buttonSortAscending_OB.TabIndex = 5;
            buttonSortAscending_OB.Text = "▲";
            buttonSortAscending_OB.Cursor = Cursors.Hand;
            toolTipMain_OB.SetToolTip(buttonSortAscending_OB, "Сортировать по возрастанию");
            buttonSortAscending_OB.Click += buttonSortAscending_OB_Click;
            // 
            // buttonSortDescending_OB
            // 
            buttonSortDescending_OB.BackColor = Color.FromArgb(70, 140, 100);
            buttonSortDescending_OB.FlatStyle = FlatStyle.Flat;
            buttonSortDescending_OB.FlatAppearance.BorderSize = 0;
            buttonSortDescending_OB.ForeColor = Color.White;
            buttonSortDescending_OB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonSortDescending_OB.Location = new Point(700, 7);
            buttonSortDescending_OB.Name = "buttonSortDescending_OB";
            buttonSortDescending_OB.Size = new Size(35, 26);
            buttonSortDescending_OB.TabIndex = 6;
            buttonSortDescending_OB.Text = "▼";
            buttonSortDescending_OB.Cursor = Cursors.Hand;
            toolTipMain_OB.SetToolTip(buttonSortDescending_OB, "Сортировать по убыванию");
            buttonSortDescending_OB.Click += buttonSortDescending_OB_Click;
            // 
            // menuStripMain_OB
            // 
            menuStripMain_OB.BackColor = Color.FromArgb(40, 80, 120);
            menuStripMain_OB.ForeColor = Color.White;
            menuStripMain_OB.Font = new Font("Segoe UI", 9F);
            menuStripMain_OB.Items.AddRange(new ToolStripItem[] { menuItemFile_OB, menuItemEdit_OB, menuItemView_OB, menuItemHelp_OB });
            menuStripMain_OB.Location = new Point(0, 0);
            menuStripMain_OB.Name = "menuStripMain_OB";
            menuStripMain_OB.Padding = new Padding(6, 3, 0, 3);
            menuStripMain_OB.Size = new Size(1100, 27);
            menuStripMain_OB.TabIndex = 3;
            // 
            // menuItemFile_OB
            // 
            menuItemFile_OB.DropDownItems.AddRange(new ToolStripItem[] { menuItemOpenProducts_OB, menuItemSaveProducts_OB, menuItemOpenSuppliers_OB, menuItemSaveSuppliers_OB, menuItemSeparator1_OB, menuItemExit_OB });
            menuItemFile_OB.Name = "menuItemFile_OB";
            menuItemFile_OB.Size = new Size(48, 20);
            menuItemFile_OB.Text = "Файл";
            // 
            // menuItemOpenProducts_OB
            // 
            menuItemOpenProducts_OB.Name = "menuItemOpenProducts_OB";
            menuItemOpenProducts_OB.ShortcutKeys = Keys.Control | Keys.O;
            menuItemOpenProducts_OB.Size = new Size(224, 22);
            menuItemOpenProducts_OB.Text = "Открыть товары...";
            menuItemOpenProducts_OB.Click += menuItemOpenProducts_OB_Click;
            // 
            // menuItemSaveProducts_OB
            // 
            menuItemSaveProducts_OB.Name = "menuItemSaveProducts_OB";
            menuItemSaveProducts_OB.ShortcutKeys = Keys.Control | Keys.S;
            menuItemSaveProducts_OB.Size = new Size(224, 22);
            menuItemSaveProducts_OB.Text = "Сохранить товары...";
            menuItemSaveProducts_OB.Click += menuItemSaveProducts_OB_Click;
            // 
            // menuItemOpenSuppliers_OB
            // 
            menuItemOpenSuppliers_OB.Name = "menuItemOpenSuppliers_OB";
            menuItemOpenSuppliers_OB.Size = new Size(224, 22);
            menuItemOpenSuppliers_OB.Text = "Открыть поставщиков...";
            menuItemOpenSuppliers_OB.Click += menuItemOpenSuppliers_OB_Click;
            // 
            // menuItemSaveSuppliers_OB
            // 
            menuItemSaveSuppliers_OB.Name = "menuItemSaveSuppliers_OB";
            menuItemSaveSuppliers_OB.Size = new Size(224, 22);
            menuItemSaveSuppliers_OB.Text = "Сохранить поставщиков...";
            menuItemSaveSuppliers_OB.Click += menuItemSaveSuppliers_OB_Click;
            // 
            // menuItemSeparator1_OB
            // 
            menuItemSeparator1_OB.Name = "menuItemSeparator1_OB";
            menuItemSeparator1_OB.Size = new Size(221, 6);
            // 
            // menuItemExit_OB
            // 
            menuItemExit_OB.Name = "menuItemExit_OB";
            menuItemExit_OB.ShortcutKeys = Keys.Alt | Keys.F4;
            menuItemExit_OB.Size = new Size(224, 22);
            menuItemExit_OB.Text = "Выход";
            menuItemExit_OB.Click += menuItemExit_OB_Click;
            // 
            // menuItemEdit_OB
            // 
            menuItemEdit_OB.DropDownItems.AddRange(new ToolStripItem[] { menuItemAddProduct_OB, menuItemDeleteProduct_OB, menuItemAddSupplier_OB, menuItemDeleteSupplier_OB });
            menuItemEdit_OB.Name = "menuItemEdit_OB";
            menuItemEdit_OB.Size = new Size(59, 20);
            menuItemEdit_OB.Text = "Правка";
            // 
            // menuItemAddProduct_OB
            // 
            menuItemAddProduct_OB.Name = "menuItemAddProduct_OB";
            menuItemAddProduct_OB.Size = new Size(196, 22);
            menuItemAddProduct_OB.Text = "Добавить товар";
            menuItemAddProduct_OB.Click += menuItemAddProduct_OB_Click;
            // 
            menuItemDeleteProduct_OB.Name = "menuItemDeleteProduct_OB";
            menuItemDeleteProduct_OB.Size = new Size(196, 22);
            menuItemDeleteProduct_OB.Text = "Удалить товар";
            menuItemDeleteProduct_OB.Click += menuItemDeleteProduct_OB_Click;
            // 
            menuItemAddSupplier_OB.Name = "menuItemAddSupplier_OB";
            menuItemAddSupplier_OB.Size = new Size(196, 22);
            menuItemAddSupplier_OB.Text = "Добавить поставщика";
            menuItemAddSupplier_OB.Click += menuItemAddSupplier_OB_Click;
            // 
            menuItemDeleteSupplier_OB.Name = "menuItemDeleteSupplier_OB";
            menuItemDeleteSupplier_OB.Size = new Size(196, 22);
            menuItemDeleteSupplier_OB.Text = "Удалить поставщика";
            menuItemDeleteSupplier_OB.Click += menuItemDeleteSupplier_OB_Click;
            // 
            // menuItemView_OB
            // 
            menuItemView_OB.DropDownItems.AddRange(new ToolStripItem[] { menuItemShowProducts_OB, menuItemShowSuppliers_OB, menuItemShowChart_OB });
            menuItemView_OB.Name = "menuItemView_OB";
            menuItemView_OB.Size = new Size(39, 20);
            menuItemView_OB.Text = "Вид";
            // 
            // menuItemShowProducts_OB
            // 
            menuItemShowProducts_OB.Name = "menuItemShowProducts_OB";
            menuItemShowProducts_OB.Size = new Size(144, 22);
            menuItemShowProducts_OB.Text = "Товары";
            menuItemShowProducts_OB.Click += menuItemShowProducts_OB_Click;
            // 
            // menuItemShowSuppliers_OB
            // 
            menuItemShowSuppliers_OB.Name = "menuItemShowSuppliers_OB";
            menuItemShowSuppliers_OB.Size = new Size(144, 22);
            menuItemShowSuppliers_OB.Text = "Поставщики";
            menuItemShowSuppliers_OB.Click += menuItemShowSuppliers_OB_Click;
            // 
            // menuItemShowChart_OB
            // 
            menuItemShowChart_OB.Name = "menuItemShowChart_OB";
            menuItemShowChart_OB.Size = new Size(144, 22);
            menuItemShowChart_OB.Text = "Диаграмма";
            menuItemShowChart_OB.Click += menuItemShowChart_OB_Click;
            // 
            // menuItemHelp_OB
            // 
            menuItemHelp_OB.DropDownItems.AddRange(new ToolStripItem[] { menuItemUserGuide_OB, menuItemAbout_OB });
            menuItemHelp_OB.Name = "menuItemHelp_OB";
            menuItemHelp_OB.Size = new Size(65, 20);
            menuItemHelp_OB.Text = "Справка";
            // 
            // menuItemUserGuide_OB
            // 
            menuItemUserGuide_OB.Name = "menuItemUserGuide_OB";
            menuItemUserGuide_OB.Size = new Size(221, 22);
            menuItemUserGuide_OB.Text = "Руководство пользователя";
            menuItemUserGuide_OB.Click += menuItemUserGuide_OB_Click;
            // 
            // menuItemAbout_OB
            // 
            menuItemAbout_OB.Name = "menuItemAbout_OB";
            menuItemAbout_OB.Size = new Size(221, 22);
            menuItemAbout_OB.Text = "О программе";
            menuItemAbout_OB.Click += menuItemAbout_OB_Click;
            // 
            // toolStripMain_OB
            // 
            toolStripMain_OB.BackColor = Color.FromArgb(52, 100, 140);
            toolStripMain_OB.ForeColor = Color.White;
            toolStripMain_OB.GripStyle = ToolStripGripStyle.Hidden;
            toolStripMain_OB.Items.AddRange(new ToolStripItem[] { buttonOpenFile_OB, buttonSaveFile_OB, buttonAddRow_OB, buttonDeleteRow_OB, buttonSearchData_OB, buttonShowChart_OB });
            toolStripMain_OB.Location = new Point(0, 27);
            toolStripMain_OB.Name = "toolStripMain_OB";
            toolStripMain_OB.Padding = new Padding(4, 2, 4, 2);
            toolStripMain_OB.Size = new Size(1100, 27);
            toolStripMain_OB.TabIndex = 2;
            toolStripMain_OB.RenderMode = ToolStripRenderMode.Professional;
            // 
            // buttonOpenFile_OB
            // 
            buttonOpenFile_OB.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonOpenFile_OB.Name = "buttonOpenFile_OB";
            buttonOpenFile_OB.Size = new Size(58, 22);
            buttonOpenFile_OB.Text = "Открыть";
            buttonOpenFile_OB.ToolTipText = "Открыть файл данных (CSV)";
            buttonOpenFile_OB.Click += menuItemOpenProducts_OB_Click;
            // 
            // buttonSaveFile_OB
            // 
            buttonSaveFile_OB.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonSaveFile_OB.Name = "buttonSaveFile_OB";
            buttonSaveFile_OB.Size = new Size(69, 22);
            buttonSaveFile_OB.Text = "Сохранить";
            buttonSaveFile_OB.ToolTipText = "Сохранить данные в CSV файл";
            buttonSaveFile_OB.Click += menuItemSaveProducts_OB_Click;
            // 
            // buttonAddRow_OB
            // 
            buttonAddRow_OB.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonAddRow_OB.Name = "buttonAddRow_OB";
            buttonAddRow_OB.Size = new Size(63, 22);
            buttonAddRow_OB.Text = "Добавить";
            buttonAddRow_OB.ToolTipText = "Добавить новую запись";
            buttonAddRow_OB.Click += buttonAddRow_OB_Click;
            // 
            // buttonDeleteRow_OB
            // 
            buttonDeleteRow_OB.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonDeleteRow_OB.Name = "buttonDeleteRow_OB";
            buttonDeleteRow_OB.Size = new Size(55, 22);
            buttonDeleteRow_OB.Text = "Удалить";
            buttonDeleteRow_OB.ToolTipText = "Удалить выбранную запись";
            buttonDeleteRow_OB.Click += buttonDeleteRow_OB_Click;
            // 
            // buttonSearchData_OB
            // 
            buttonSearchData_OB.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonSearchData_OB.Name = "buttonSearchData_OB";
            buttonSearchData_OB.Size = new Size(46, 22);
            buttonSearchData_OB.Text = "Поиск";
            buttonSearchData_OB.ToolTipText = "Поиск по данным";
            buttonSearchData_OB.Click += buttonExecuteSearch_OB_Click;
            // 
            // buttonShowChart_OB
            // 
            buttonShowChart_OB.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonShowChart_OB.Name = "buttonShowChart_OB";
            buttonShowChart_OB.Size = new Size(74, 22);
            buttonShowChart_OB.Text = "Диаграмма";
            buttonShowChart_OB.ToolTipText = "Показать диаграмму товаров";
            buttonShowChart_OB.Click += buttonShowChart_OB_Click;
            // 
            // tabControlMain_OB
            // 
            tabControlMain_OB.Controls.Add(tabPageProducts_OB);
            tabControlMain_OB.Controls.Add(tabPageSuppliers_OB);
            tabControlMain_OB.Controls.Add(tabPageStatistics_OB);
            tabControlMain_OB.Controls.Add(tabPageChart_OB);
            tabControlMain_OB.Dock = DockStyle.Fill;
            tabControlMain_OB.Location = new Point(0, 89);
            tabControlMain_OB.Name = "tabControlMain_OB";
            tabControlMain_OB.SelectedIndex = 0;
            tabControlMain_OB.Size = new Size(1100, 539);
            tabControlMain_OB.TabIndex = 0;
            tabControlMain_OB.SelectedIndexChanged += tabControlMain_OB_SelectedIndexChanged;
            // 
            // tabPageProducts_OB
            // 
            tabPageProducts_OB.Controls.Add(dataGridViewProducts_OB);
            tabPageProducts_OB.Location = new Point(4, 24);
            tabPageProducts_OB.Name = "tabPageProducts_OB";
            tabPageProducts_OB.Padding = new Padding(3);
            tabPageProducts_OB.Size = new Size(1092, 511);
            tabPageProducts_OB.TabIndex = 0;
            tabPageProducts_OB.Text = "Товары";
            // 
            // dataGridViewProducts_OB
            // 
            dataGridViewProducts_OB.AllowUserToAddRows = false;
            dataGridViewProducts_OB.AllowUserToDeleteRows = false;
            dataGridViewProducts_OB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewProducts_OB.BackgroundColor = Color.FromArgb(240, 245, 250);
            dataGridViewProducts_OB.BorderStyle = BorderStyle.None;
            dataGridViewProducts_OB.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewProducts_OB.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewProducts_OB.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(50, 100, 150),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F),
                SelectionBackColor = Color.FromArgb(50, 100, 150),
                SelectionForeColor = Color.White,
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(0, 4, 0, 4)
            };
            dataGridViewProducts_OB.ColumnHeadersHeight = 36;
            dataGridViewProducts_OB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewProducts_OB.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 30, 30),
                Font = new Font("Segoe UI", 9F),
                SelectionBackColor = Color.FromArgb(200, 225, 255),
                SelectionForeColor = Color.Black,
                Padding = new Padding(4, 2, 4, 2)
            };
            dataGridViewProducts_OB.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(245, 248, 252)
            };
            dataGridViewProducts_OB.EnableHeadersVisualStyles = false;
            dataGridViewProducts_OB.GridColor = Color.FromArgb(220, 230, 240);
            dataGridViewProducts_OB.RowHeadersVisible = false;
            dataGridViewProducts_OB.RowTemplate.Height = 30;
            dataGridViewProducts_OB.Columns.AddRange(new DataGridViewColumn[] { ColCode_OB, ColName_OB, ColCategory_OB, ColQuantity_OB, ColUnit_OB, ColUnitPrice_OB, ColUnitWeight_OB, ColDescription_OB, ColSupplierNumber_OB, ColMinStock_OB, ColTotalCost_OB, ColTotalWeight_OB });
            dataGridViewProducts_OB.Dock = DockStyle.Fill;
            dataGridViewProducts_OB.Location = new Point(3, 3);
            dataGridViewProducts_OB.Name = "dataGridViewProducts_OB";
            dataGridViewProducts_OB.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProducts_OB.Size = new Size(1086, 505);
            dataGridViewProducts_OB.TabIndex = 0;
            dataGridViewProducts_OB.CellEndEdit += dataGridViewProducts_OB_CellEndEdit;
            // 
            // tabPageSuppliers_OB
            // 
            tabPageSuppliers_OB.Controls.Add(dataGridViewSuppliers_OB);
            tabPageSuppliers_OB.Location = new Point(4, 24);
            tabPageSuppliers_OB.Name = "tabPageSuppliers_OB";
            tabPageSuppliers_OB.Padding = new Padding(3);
            tabPageSuppliers_OB.Size = new Size(1092, 511);
            tabPageSuppliers_OB.TabIndex = 1;
            tabPageSuppliers_OB.Text = "Поставщики";
            // 
            // dataGridViewSuppliers_OB
            // 
            dataGridViewSuppliers_OB.AllowUserToAddRows = false;
            dataGridViewSuppliers_OB.AllowUserToDeleteRows = false;
            dataGridViewSuppliers_OB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSuppliers_OB.BackgroundColor = Color.FromArgb(240, 248, 240);
            dataGridViewSuppliers_OB.BorderStyle = BorderStyle.None;
            dataGridViewSuppliers_OB.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewSuppliers_OB.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewSuppliers_OB.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(60, 130, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F),
                SelectionBackColor = Color.FromArgb(60, 130, 80),
                SelectionForeColor = Color.White,
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(0, 4, 0, 4)
            };
            dataGridViewSuppliers_OB.ColumnHeadersHeight = 36;
            dataGridViewSuppliers_OB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewSuppliers_OB.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 30, 30),
                Font = new Font("Segoe UI", 9F),
                SelectionBackColor = Color.FromArgb(200, 235, 210),
                SelectionForeColor = Color.Black,
                Padding = new Padding(4, 2, 4, 2)
            };
            dataGridViewSuppliers_OB.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(245, 252, 245)
            };
            dataGridViewSuppliers_OB.EnableHeadersVisualStyles = false;
            dataGridViewSuppliers_OB.GridColor = Color.FromArgb(220, 240, 220);
            dataGridViewSuppliers_OB.RowHeadersVisible = false;
            dataGridViewSuppliers_OB.RowTemplate.Height = 30;
            dataGridViewSuppliers_OB.Columns.AddRange(new DataGridViewColumn[] { ColSupNumber_OB, ColSupFullName_OB, ColSupPhone_OB, ColSupAddress_OB, ColSupDeliveryDays_OB, ColSupDeliveryQty_OB });
            dataGridViewSuppliers_OB.Dock = DockStyle.Fill;
            dataGridViewSuppliers_OB.Location = new Point(3, 3);
            dataGridViewSuppliers_OB.Name = "dataGridViewSuppliers_OB";
            dataGridViewSuppliers_OB.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSuppliers_OB.Size = new Size(1086, 505);
            dataGridViewSuppliers_OB.TabIndex = 0;
            dataGridViewSuppliers_OB.CellEndEdit += dataGridViewSuppliers_OB_CellEndEdit;
            // 
            // tabPageStatistics_OB
            // 
            tabPageStatistics_OB.Controls.Add(textBoxStatistics_OB);
            tabPageStatistics_OB.Location = new Point(4, 24);
            tabPageStatistics_OB.Name = "tabPageStatistics_OB";
            tabPageStatistics_OB.Padding = new Padding(3);
            tabPageStatistics_OB.Size = new Size(1092, 511);
            tabPageStatistics_OB.TabIndex = 2;
            tabPageStatistics_OB.Text = "Статистика";
            // 
            // textBoxStatistics_OB
            // 
            textBoxStatistics_OB.BackColor = Color.FromArgb(250, 252, 255);
            textBoxStatistics_OB.BorderStyle = BorderStyle.None;
            textBoxStatistics_OB.Dock = DockStyle.Fill;
            textBoxStatistics_OB.Font = new Font("Consolas", 11F);
            textBoxStatistics_OB.ForeColor = Color.FromArgb(30, 50, 80);
            textBoxStatistics_OB.Location = new Point(3, 3);
            textBoxStatistics_OB.Multiline = true;
            textBoxStatistics_OB.Name = "textBoxStatistics_OB";
            textBoxStatistics_OB.ReadOnly = true;
            textBoxStatistics_OB.ScrollBars = ScrollBars.Vertical;
            textBoxStatistics_OB.Size = new Size(1086, 505);
            textBoxStatistics_OB.TabIndex = 0;
            // 
            // tabPageChart_OB
            // 
            tabPageChart_OB.Controls.Add(panelChart_OB);
            tabPageChart_OB.Controls.Add(panelChartFilter_OB);
            tabPageChart_OB.Location = new Point(4, 24);
            tabPageChart_OB.Name = "tabPageChart_OB";
            tabPageChart_OB.Padding = new Padding(3);
            tabPageChart_OB.Size = new Size(1092, 511);
            tabPageChart_OB.TabIndex = 3;
            tabPageChart_OB.Text = "Диаграмма";
            // 
            // panelChartFilter_OB
            // 
            panelChartFilter_OB.BackColor = Color.FromArgb(235, 240, 250);
            panelChartFilter_OB.Controls.Add(labelChartFilter_OB);
            panelChartFilter_OB.Controls.Add(comboBoxChartMetric_OB);
            panelChartFilter_OB.Dock = DockStyle.Top;
            panelChartFilter_OB.Location = new Point(3, 3);
            panelChartFilter_OB.Name = "panelChartFilter_OB";
            panelChartFilter_OB.Padding = new Padding(5);
            panelChartFilter_OB.Size = new Size(1086, 38);
            panelChartFilter_OB.TabIndex = 1;
            // 
            // labelChartFilter_OB
            // 
            labelChartFilter_OB.AutoSize = true;
            labelChartFilter_OB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelChartFilter_OB.ForeColor = Color.FromArgb(40, 80, 120);
            labelChartFilter_OB.Location = new Point(8, 10);
            labelChartFilter_OB.Name = "labelChartFilter_OB";
            labelChartFilter_OB.Size = new Size(140, 15);
            labelChartFilter_OB.TabIndex = 0;
            labelChartFilter_OB.Text = "Показать по критерию:";
            // 
            // comboBoxChartMetric_OB
            // 
            comboBoxChartMetric_OB.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxChartMetric_OB.Items.AddRange(new object[] { "Общая стоимость", "Количество на складе", "Цена за единицу", "Общий вес" });
            comboBoxChartMetric_OB.Location = new Point(160, 7);
            comboBoxChartMetric_OB.Name = "comboBoxChartMetric_OB";
            comboBoxChartMetric_OB.Size = new Size(200, 23);
            comboBoxChartMetric_OB.TabIndex = 1;
            comboBoxChartMetric_OB.SelectedIndex = 0;
            comboBoxChartMetric_OB.SelectedIndexChanged += comboBoxChartMetric_OB_SelectedIndexChanged;
            toolTipMain_OB.SetToolTip(comboBoxChartMetric_OB, "Выберите критерий для построения диаграммы");
            // 
            // panelChart_OB
            // 
            panelChart_OB.BackColor = Color.FromArgb(252, 253, 255);
            panelChart_OB.Dock = DockStyle.Fill;
            panelChart_OB.Location = new Point(3, 3);
            panelChart_OB.Name = "panelChart_OB";
            panelChart_OB.Size = new Size(1086, 505);
            panelChart_OB.TabIndex = 0;
            panelChart_OB.Paint += panelChart_OB_Paint;
            panelChart_OB.Resize += panelChart_OB_Resize;
            // 
            // ColCode_OB
            // 
            ColCode_OB.HeaderText = "Код";
            ColCode_OB.Name = "ColCode_OB";
            ColCode_OB.ValueType = typeof(int);
            // 
            // ColName_OB
            // 
            ColName_OB.HeaderText = "Название";
            ColName_OB.Name = "ColName_OB";
            // 
            // ColCategory_OB
            // 
            ColCategory_OB.HeaderText = "Категория";
            ColCategory_OB.Name = "ColCategory_OB";
            // 
            // ColQuantity_OB
            // 
            ColQuantity_OB.HeaderText = "Количество";
            ColQuantity_OB.Name = "ColQuantity_OB";
            ColQuantity_OB.ValueType = typeof(int);
            // 
            // ColUnit_OB
            // 
            ColUnit_OB.HeaderText = "Ед. изм.";
            ColUnit_OB.Name = "ColUnit_OB";
            // 
            // ColUnitPrice_OB
            // 
            ColUnitPrice_OB.HeaderText = "Цена за ед.";
            ColUnitPrice_OB.Name = "ColUnitPrice_OB";
            ColUnitPrice_OB.ValueType = typeof(decimal);
            // 
            // ColUnitWeight_OB
            // 
            ColUnitWeight_OB.HeaderText = "Вес ед. (кг)";
            ColUnitWeight_OB.Name = "ColUnitWeight_OB";
            ColUnitWeight_OB.ValueType = typeof(decimal);
            // 
            // ColDescription_OB
            // 
            ColDescription_OB.HeaderText = "Описание";
            ColDescription_OB.Name = "ColDescription_OB";
            // 
            // ColSupplierNumber_OB
            // 
            ColSupplierNumber_OB.HeaderText = "№ поставщика";
            ColSupplierNumber_OB.Name = "ColSupplierNumber_OB";
            ColSupplierNumber_OB.ValueType = typeof(int);
            // 
            // ColMinStock_OB
            // 
            ColMinStock_OB.HeaderText = "Мин. остаток";
            ColMinStock_OB.Name = "ColMinStock_OB";
            ColMinStock_OB.ValueType = typeof(int);
            // 
            // ColTotalCost_OB
            // 
            ColTotalCost_OB.HeaderText = "Общая стоимость";
            ColTotalCost_OB.Name = "ColTotalCost_OB";
            ColTotalCost_OB.ReadOnly = true;
            ColTotalCost_OB.ValueType = typeof(decimal);
            // 
            // ColTotalWeight_OB
            // 
            ColTotalWeight_OB.HeaderText = "Общий вес (кг)";
            ColTotalWeight_OB.Name = "ColTotalWeight_OB";
            ColTotalWeight_OB.ReadOnly = true;
            ColTotalWeight_OB.ValueType = typeof(decimal);
            // 
            // ColSupNumber_OB
            // 
            ColSupNumber_OB.HeaderText = "Номер";
            ColSupNumber_OB.Name = "ColSupNumber_OB";
            ColSupNumber_OB.ValueType = typeof(int);
            // 
            // ColSupFullName_OB
            // 
            ColSupFullName_OB.HeaderText = "ФИО поставщика";
            ColSupFullName_OB.Name = "ColSupFullName_OB";
            // 
            // ColSupPhone_OB
            // 
            ColSupPhone_OB.HeaderText = "Телефон";
            ColSupPhone_OB.Name = "ColSupPhone_OB";
            // 
            // ColSupAddress_OB
            // 
            ColSupAddress_OB.HeaderText = "Адрес";
            ColSupAddress_OB.Name = "ColSupAddress_OB";
            // 
            // ColSupDeliveryDays_OB
            // 
            ColSupDeliveryDays_OB.HeaderText = "Срок поставки (дн.)";
            ColSupDeliveryDays_OB.Name = "ColSupDeliveryDays_OB";
            ColSupDeliveryDays_OB.ValueType = typeof(int);
            // 
            // ColSupDeliveryQty_OB
            // 
            ColSupDeliveryQty_OB.HeaderText = "Кол-во в поставке";
            ColSupDeliveryQty_OB.Name = "ColSupDeliveryQty_OB";
            ColSupDeliveryQty_OB.ValueType = typeof(int);
            // 
            // panelSearch_OB
            // 
            panelSearch_OB.Controls.Add(labelSearch_OB);
            panelSearch_OB.Controls.Add(textBoxSearch_OB);
            panelSearch_OB.Controls.Add(buttonExecuteSearch_OB);
            panelSearch_OB.Controls.Add(buttonResetFilter_OB);
            panelSearch_OB.Controls.Add(labelSort_OB);
            panelSearch_OB.Controls.Add(comboBoxSortField_OB);
            panelSearch_OB.Controls.Add(buttonSortAscending_OB);
            panelSearch_OB.Controls.Add(buttonSortDescending_OB);
            panelSearch_OB.BackColor = Color.FromArgb(235, 240, 250);
            panelSearch_OB.Dock = DockStyle.Top;
            panelSearch_OB.Location = new Point(0, 49);
            panelSearch_OB.Name = "panelSearch_OB";
            panelSearch_OB.Padding = new Padding(5);
            panelSearch_OB.Size = new Size(1100, 40);
            panelSearch_OB.TabIndex = 1;
            // 
            // statusStripMain_OB
            // 
            statusStripMain_OB.BackColor = Color.FromArgb(40, 80, 120);
            statusStripMain_OB.Items.AddRange(new ToolStripItem[] { statusLabelInfo_OB });
            statusStripMain_OB.Location = new Point(0, 628);
            statusStripMain_OB.Name = "statusStripMain_OB";
            statusStripMain_OB.Size = new Size(1100, 22);
            statusStripMain_OB.SizingGrip = false;
            statusStripMain_OB.TabIndex = 4;
            // 
            // statusLabelInfo_OB
            // 
            statusLabelInfo_OB.ForeColor = Color.White;
            statusLabelInfo_OB.Name = "statusLabelInfo_OB";
            statusLabelInfo_OB.Size = new Size(45, 17);
            statusLabelInfo_OB.Text = "Готово";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9F);
            ClientSize = new Size(1100, 650);
            Controls.Add(tabControlMain_OB);
            Controls.Add(panelSearch_OB);
            Controls.Add(toolStripMain_OB);
            Controls.Add(menuStripMain_OB);
            Controls.Add(statusStripMain_OB);
            MainMenuStrip = menuStripMain_OB;
            MinimumSize = new Size(800, 500);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Оптовая база — Управление товарами и поставщиками";
            menuStripMain_OB.ResumeLayout(false);
            menuStripMain_OB.PerformLayout();
            toolStripMain_OB.ResumeLayout(false);
            toolStripMain_OB.PerformLayout();
            tabControlMain_OB.ResumeLayout(false);
            tabPageProducts_OB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts_OB).EndInit();
            tabPageSuppliers_OB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewSuppliers_OB).EndInit();
            tabPageStatistics_OB.ResumeLayout(false);
            tabPageStatistics_OB.PerformLayout();
            tabPageChart_OB.ResumeLayout(false);
            panelSearch_OB.ResumeLayout(false);
            panelSearch_OB.PerformLayout();
            statusStripMain_OB.ResumeLayout(false);
            statusStripMain_OB.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // ---- Menu ----
        private MenuStrip menuStripMain_OB;
        private ToolStripMenuItem menuItemFile_OB;
        private ToolStripMenuItem menuItemOpenProducts_OB;
        private ToolStripMenuItem menuItemSaveProducts_OB;
        private ToolStripMenuItem menuItemOpenSuppliers_OB;
        private ToolStripMenuItem menuItemSaveSuppliers_OB;
        private ToolStripSeparator menuItemSeparator1_OB;
        private ToolStripMenuItem menuItemExit_OB;
        private ToolStripMenuItem menuItemEdit_OB;
        private ToolStripMenuItem menuItemAddProduct_OB;
        private ToolStripMenuItem menuItemDeleteProduct_OB;
        private ToolStripMenuItem menuItemAddSupplier_OB;
        private ToolStripMenuItem menuItemDeleteSupplier_OB;
        private ToolStripMenuItem menuItemView_OB;
        private ToolStripMenuItem menuItemShowProducts_OB;
        private ToolStripMenuItem menuItemShowSuppliers_OB;
        private ToolStripMenuItem menuItemShowChart_OB;
        private ToolStripMenuItem menuItemHelp_OB;
        private ToolStripMenuItem menuItemUserGuide_OB;
        private ToolStripMenuItem menuItemAbout_OB;

        // ---- ToolStrip ----
        private ToolStrip toolStripMain_OB;
        private ToolStripButton buttonOpenFile_OB;
        private ToolStripButton buttonSaveFile_OB;
        private ToolStripButton buttonAddRow_OB;
        private ToolStripButton buttonDeleteRow_OB;
        private ToolStripButton buttonSearchData_OB;
        private ToolStripButton buttonShowChart_OB;

        // ---- Tabs ----
        private TabControl tabControlMain_OB;
        private TabPage tabPageProducts_OB;
        private TabPage tabPageSuppliers_OB;
        private TabPage tabPageStatistics_OB;
        private TabPage tabPageChart_OB;

        // ---- Grids ----
        private DataGridView dataGridViewProducts_OB;
        private DataGridView dataGridViewSuppliers_OB;

        // ---- Search / Sort ----
        private Panel panelSearch_OB;
        private Label labelSearch_OB;
        private TextBox textBoxSearch_OB;
        private Button buttonExecuteSearch_OB;
        private Button buttonResetFilter_OB;
        private ComboBox comboBoxSortField_OB;
        private Button buttonSortAscending_OB;
        private Button buttonSortDescending_OB;
        private Label labelSort_OB;

        // ---- Statistics ----
        private TextBox textBoxStatistics_OB;

        // ---- Chart ----
        private Panel panelChart_OB;
        private Panel panelChartFilter_OB;
        private Label labelChartFilter_OB;
        private ComboBox comboBoxChartMetric_OB;

        // ---- Status ----
        private StatusStrip statusStripMain_OB;
        private ToolStripStatusLabel statusLabelInfo_OB;

        // ---- ToolTip ----
        private ToolTip toolTipMain_OB;
        private DataGridViewTextBoxColumn ColCode_OB;
        private DataGridViewTextBoxColumn ColName_OB;
        private DataGridViewTextBoxColumn ColCategory_OB;
        private DataGridViewTextBoxColumn ColQuantity_OB;
        private DataGridViewTextBoxColumn ColUnit_OB;
        private DataGridViewTextBoxColumn ColUnitPrice_OB;
        private DataGridViewTextBoxColumn ColUnitWeight_OB;
        private DataGridViewTextBoxColumn ColDescription_OB;
        private DataGridViewTextBoxColumn ColSupplierNumber_OB;
        private DataGridViewTextBoxColumn ColMinStock_OB;
        private DataGridViewTextBoxColumn ColTotalCost_OB;
        private DataGridViewTextBoxColumn ColTotalWeight_OB;
        private DataGridViewTextBoxColumn ColSupNumber_OB;
        private DataGridViewTextBoxColumn ColSupFullName_OB;
        private DataGridViewTextBoxColumn ColSupPhone_OB;
        private DataGridViewTextBoxColumn ColSupAddress_OB;
        private DataGridViewTextBoxColumn ColSupDeliveryDays_OB;
        private DataGridViewTextBoxColumn ColSupDeliveryQty_OB;
    }
}
