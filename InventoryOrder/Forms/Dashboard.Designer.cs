namespace InventoryOrder.Forms
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderDate = new System.Windows.Forms.Label();
            this.kpiRow = new System.Windows.Forms.TableLayoutPanel();
            this.panelSales = new System.Windows.Forms.Panel();
            this.lblSalesToday = new System.Windows.Forms.Label();
            this.lblSalesTitle = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTotalFatora = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelExpenses = new System.Windows.Forms.Panel();
            this.lblExpensesToday = new System.Windows.Forms.Label();
            this.lblExpensesTitle = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblTotalClients = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblTotalProducts = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelLowStock = new System.Windows.Forms.Panel();
            this.panelLowShell = new System.Windows.Forms.Panel();
            this.dgvLowStock = new System.Windows.Forms.DataGridView();
            this.panelLowHeader = new System.Windows.Forms.Panel();
            this.lblLowStockTitle = new System.Windows.Forms.Label();
            this.panelLowSearch = new System.Windows.Forms.Panel();
            this.txtLowStockSearch = new System.Windows.Forms.TextBox();
            this.lblLowStockSearch = new System.Windows.Forms.Label();
            this.panelLowAccent = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            this.kpiRow.SuspendLayout();
            this.panelSales.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panelExpenses.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panelLowStock.SuspendLayout();
            this.panelLowShell.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).BeginInit();
            this.panelLowHeader.SuspendLayout();
            this.panelLowSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.panelHeader.Controls.Add(this.lblHeaderDate);
            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.panelHeader.Size = new System.Drawing.Size(1224, 58);
            this.panelHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(1024, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblHeaderTitle.Size = new System.Drawing.Size(180, 58);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "لوحة التحكم";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeaderDate
            // 
            this.lblHeaderDate.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHeaderDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHeaderDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(200)))), ((int)(((byte)(220)))));
            this.lblHeaderDate.Location = new System.Drawing.Point(604, 0);
            this.lblHeaderDate.Name = "lblHeaderDate";
            this.lblHeaderDate.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblHeaderDate.Size = new System.Drawing.Size(420, 58);
            this.lblHeaderDate.TabIndex = 1;
            this.lblHeaderDate.Text = "التاريخ";
            this.lblHeaderDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // kpiRow
            // 
            this.kpiRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.kpiRow.ColumnCount = 5;
            this.kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.kpiRow.Controls.Add(this.panelSales, 0, 0);
            this.kpiRow.Controls.Add(this.panel2, 1, 0);
            this.kpiRow.Controls.Add(this.panelExpenses, 2, 0);
            this.kpiRow.Controls.Add(this.panel4, 3, 0);
            this.kpiRow.Controls.Add(this.panel3, 4, 0);
            this.kpiRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.kpiRow.Location = new System.Drawing.Point(0, 58);
            this.kpiRow.Name = "kpiRow";
            this.kpiRow.Padding = new System.Windows.Forms.Padding(16, 10, 16, 4);
            this.kpiRow.RowCount = 1;
            this.kpiRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kpiRow.Size = new System.Drawing.Size(1224, 240);
            this.kpiRow.TabIndex = 1;
            // 
            // panelSales
            // 
            this.panelSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.panelSales.Controls.Add(this.lblSalesToday);
            this.panelSales.Controls.Add(this.lblSalesTitle);
            this.panelSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSales.Location = new System.Drawing.Point(978, 14);
            this.panelSales.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.panelSales.Name = "panelSales";
            this.panelSales.Size = new System.Drawing.Size(222, 218);
            this.panelSales.TabIndex = 0;
            // 
            // lblSalesToday
            // 
            this.lblSalesToday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalesToday.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSalesToday.ForeColor = System.Drawing.Color.White;
            this.lblSalesToday.Location = new System.Drawing.Point(0, 42);
            this.lblSalesToday.Name = "lblSalesToday";
            this.lblSalesToday.Size = new System.Drawing.Size(222, 176);
            this.lblSalesToday.TabIndex = 1;
            this.lblSalesToday.Text = "0.00";
            this.lblSalesToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSalesTitle
            // 
            this.lblSalesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSalesTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblSalesTitle.Location = new System.Drawing.Point(0, 0);
            this.lblSalesTitle.Name = "lblSalesTitle";
            this.lblSalesTitle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblSalesTitle.Size = new System.Drawing.Size(222, 42);
            this.lblSalesTitle.TabIndex = 0;
            this.lblSalesTitle.Text = "مبيعات اليوم";
            this.lblSalesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(140)))));
            this.panel2.Controls.Add(this.lblTotalFatora);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(740, 14);
            this.panel2.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(222, 218);
            this.panel2.TabIndex = 1;
            // 
            // lblTotalFatora
            // 
            this.lblTotalFatora.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalFatora.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalFatora.ForeColor = System.Drawing.Color.White;
            this.lblTotalFatora.Location = new System.Drawing.Point(0, 42);
            this.lblTotalFatora.Name = "lblTotalFatora";
            this.lblTotalFatora.Size = new System.Drawing.Size(222, 176);
            this.lblTotalFatora.TabIndex = 1;
            this.lblTotalFatora.Text = "0";
            this.lblTotalFatora.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.label2.Size = new System.Drawing.Size(222, 42);
            this.label2.TabIndex = 0;
            this.label2.Text = "عدد الفواتير";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelExpenses
            // 
            this.panelExpenses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.panelExpenses.Controls.Add(this.lblExpensesToday);
            this.panelExpenses.Controls.Add(this.lblExpensesTitle);
            this.panelExpenses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelExpenses.Location = new System.Drawing.Point(502, 14);
            this.panelExpenses.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.panelExpenses.Name = "panelExpenses";
            this.panelExpenses.Size = new System.Drawing.Size(222, 218);
            this.panelExpenses.TabIndex = 2;
            // 
            // lblExpensesToday
            // 
            this.lblExpensesToday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExpensesToday.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblExpensesToday.ForeColor = System.Drawing.Color.White;
            this.lblExpensesToday.Location = new System.Drawing.Point(0, 42);
            this.lblExpensesToday.Name = "lblExpensesToday";
            this.lblExpensesToday.Size = new System.Drawing.Size(222, 176);
            this.lblExpensesToday.TabIndex = 1;
            this.lblExpensesToday.Text = "0.00";
            this.lblExpensesToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblExpensesTitle
            // 
            this.lblExpensesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblExpensesTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblExpensesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblExpensesTitle.Location = new System.Drawing.Point(0, 0);
            this.lblExpensesTitle.Name = "lblExpensesTitle";
            this.lblExpensesTitle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblExpensesTitle.Size = new System.Drawing.Size(222, 42);
            this.lblExpensesTitle.TabIndex = 0;
            this.lblExpensesTitle.Text = "مصروفات اليوم";
            this.lblExpensesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(98)))), ((int)(((byte)(108)))));
            this.panel4.Controls.Add(this.lblTotalClients);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(264, 14);
            this.panel4.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(222, 218);
            this.panel4.TabIndex = 3;
            // 
            // lblTotalClients
            // 
            this.lblTotalClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalClients.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalClients.ForeColor = System.Drawing.Color.White;
            this.lblTotalClients.Location = new System.Drawing.Point(0, 42);
            this.lblTotalClients.Name = "lblTotalClients";
            this.lblTotalClients.Size = new System.Drawing.Size(222, 176);
            this.lblTotalClients.TabIndex = 1;
            this.lblTotalClients.Text = "0";
            this.lblTotalClients.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Top;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.label4.Size = new System.Drawing.Size(222, 42);
            this.label4.TabIndex = 0;
            this.label4.Text = "عدد العملاء";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.panel3.Controls.Add(this.lblTotalProducts);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(24, 14);
            this.panel3.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(224, 218);
            this.panel3.TabIndex = 4;
            // 
            // lblTotalProducts
            // 
            this.lblTotalProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalProducts.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalProducts.ForeColor = System.Drawing.Color.White;
            this.lblTotalProducts.Location = new System.Drawing.Point(0, 42);
            this.lblTotalProducts.Name = "lblTotalProducts";
            this.lblTotalProducts.Size = new System.Drawing.Size(224, 176);
            this.lblTotalProducts.TabIndex = 1;
            this.lblTotalProducts.Text = "0";
            this.lblTotalProducts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.label3.Size = new System.Drawing.Size(224, 42);
            this.label3.TabIndex = 0;
            this.label3.Text = "عدد المنتجات";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelLowStock
            // 
            this.panelLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.panelLowStock.Controls.Add(this.panelLowShell);
            this.panelLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLowStock.Location = new System.Drawing.Point(0, 298);
            this.panelLowStock.Name = "panelLowStock";
            this.panelLowStock.Padding = new System.Windows.Forms.Padding(16, 14, 16, 10);
            this.panelLowStock.Size = new System.Drawing.Size(1224, 350);
            this.panelLowStock.TabIndex = 2;
            // 
            // panelLowShell
            // 
            this.panelLowShell.BackColor = System.Drawing.Color.White;
            this.panelLowShell.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLowShell.Controls.Add(this.dgvLowStock);
            this.panelLowShell.Controls.Add(this.panelLowHeader);
            this.panelLowShell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLowShell.Location = new System.Drawing.Point(16, 14);
            this.panelLowShell.Name = "panelLowShell";
            this.panelLowShell.Size = new System.Drawing.Size(1192, 326);
            this.panelLowShell.TabIndex = 0;
            // 
            // dgvLowStock
            // 
            this.dgvLowStock.AllowUserToAddRows = false;
            this.dgvLowStock.AllowUserToDeleteRows = false;
            this.dgvLowStock.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvLowStock.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLowStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLowStock.BackgroundColor = System.Drawing.Color.White;
            this.dgvLowStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLowStock.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial Narrow", 10.86792F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLowStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLowStock.ColumnHeadersHeight = 36;
            this.dgvLowStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial Narrow", 10.86792F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLowStock.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLowStock.EnableHeadersVisualStyles = false;
            this.dgvLowStock.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(215)))), ((int)(((byte)(220)))));
            this.dgvLowStock.Location = new System.Drawing.Point(0, 42);
            this.dgvLowStock.MultiSelect = false;
            this.dgvLowStock.Name = "dgvLowStock";
            this.dgvLowStock.ReadOnly = true;
            this.dgvLowStock.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvLowStock.RowHeadersVisible = false;
            this.dgvLowStock.RowHeadersWidth = 47;
            this.dgvLowStock.RowTemplate.Height = 36;
            this.dgvLowStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLowStock.Size = new System.Drawing.Size(1190, 282);
            this.dgvLowStock.TabIndex = 1;
            this.dgvLowStock.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLowStock_CellContentClick);
            this.dgvLowStock.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLowStock_CellDoubleClick);
            // 
            // panelLowHeader
            // 
            this.panelLowHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.panelLowHeader.Controls.Add(this.lblLowStockTitle);
            this.panelLowHeader.Controls.Add(this.panelLowSearch);
            this.panelLowHeader.Controls.Add(this.panelLowAccent);
            this.panelLowHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLowHeader.Location = new System.Drawing.Point(0, 0);
            this.panelLowHeader.Name = "panelLowHeader";
            this.panelLowHeader.Size = new System.Drawing.Size(1190, 42);
            this.panelLowHeader.TabIndex = 0;
            // 
            // lblLowStockTitle
            // 
            this.lblLowStockTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblLowStockTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.lblLowStockTitle.Location = new System.Drawing.Point(0, 0);
            this.lblLowStockTitle.Name = "lblLowStockTitle";
            this.lblLowStockTitle.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.lblLowStockTitle.Size = new System.Drawing.Size(560, 42);
            this.lblLowStockTitle.TabIndex = 0;
            this.lblLowStockTitle.Text = "تنبيه نقص المخزون";
            this.lblLowStockTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelLowSearch
            // 
            this.panelLowSearch.Controls.Add(this.txtLowStockSearch);
            this.panelLowSearch.Controls.Add(this.lblLowStockSearch);
            this.panelLowSearch.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelLowSearch.Location = new System.Drawing.Point(615, 0);
            this.panelLowSearch.Name = "panelLowSearch";
            this.panelLowSearch.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.panelLowSearch.Size = new System.Drawing.Size(570, 42);
            this.panelLowSearch.TabIndex = 2;
            // 
            // txtLowStockSearch
            // 
            this.txtLowStockSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLowStockSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLowStockSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLowStockSearch.Location = new System.Drawing.Point(8, 6);
            this.txtLowStockSearch.Name = "txtLowStockSearch";
            this.txtLowStockSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtLowStockSearch.Size = new System.Drawing.Size(454, 28);
            this.txtLowStockSearch.TabIndex = 0;
            this.txtLowStockSearch.TextChanged += new System.EventHandler(this.txtLowStockSearch_TextChanged);
            // 
            // lblLowStockSearch
            // 
            this.lblLowStockSearch.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblLowStockSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLowStockSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.lblLowStockSearch.Location = new System.Drawing.Point(462, 6);
            this.lblLowStockSearch.Name = "lblLowStockSearch";
            this.lblLowStockSearch.Size = new System.Drawing.Size(100, 30);
            this.lblLowStockSearch.TabIndex = 1;
            this.lblLowStockSearch.Text = "بحث كود/فاتورة";
            this.lblLowStockSearch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelLowAccent
            // 
            this.panelLowAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.panelLowAccent.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelLowAccent.Location = new System.Drawing.Point(1185, 0);
            this.panelLowAccent.Name = "panelLowAccent";
            this.panelLowAccent.Size = new System.Drawing.Size(5, 42);
            this.panelLowAccent.TabIndex = 1;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1224, 648);
            this.Controls.Add(this.panelLowStock);
            this.Controls.Add(this.kpiRow);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Arial Narrow", 10.86792F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Dashboard";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard (F5)";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.Enter += new System.EventHandler(this.Dashboard_Enter);
            this.panelHeader.ResumeLayout(false);
            this.kpiRow.ResumeLayout(false);
            this.panelSales.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panelExpenses.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panelLowStock.ResumeLayout(false);
            this.panelLowShell.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).EndInit();
            this.panelLowHeader.ResumeLayout(false);
            this.panelLowSearch.ResumeLayout(false);
            this.panelLowSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLowSearch;
        private System.Windows.Forms.TextBox txtLowStockSearch;
        private System.Windows.Forms.Label lblLowStockSearch;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderDate;
        private System.Windows.Forms.TableLayoutPanel kpiRow;
        private System.Windows.Forms.Panel panelSales;
        private System.Windows.Forms.Label lblSalesToday;
        private System.Windows.Forms.Label lblSalesTitle;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTotalFatora;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelExpenses;
        private System.Windows.Forms.Label lblExpensesToday;
        private System.Windows.Forms.Label lblExpensesTitle;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblTotalClients;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblTotalProducts;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panelLowStock;
        private System.Windows.Forms.Panel panelLowShell;
        private System.Windows.Forms.DataGridView dgvLowStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFatora;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMinQty;
        private System.Windows.Forms.Panel panelLowHeader;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.Panel panelLowAccent;
    }
}
