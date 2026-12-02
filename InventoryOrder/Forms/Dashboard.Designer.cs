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
            this.btnRefreshDash = new System.Windows.Forms.Button();
            this.lblLastRefresh = new System.Windows.Forms.Label();
            this.lblHeaderDate = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.panelNetToday = new System.Windows.Forms.Panel();
            this.lblNetToday = new System.Windows.Forms.Label();
            this.lblPeriodSummary = new System.Windows.Forms.Label();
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
            this.lblEmptyLowStock = new System.Windows.Forms.Label();
            this.dgvLowStock = new System.Windows.Forms.DataGridView();
            this.colBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFatora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMinQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panelLowHeader = new System.Windows.Forms.Panel();
            this.lblLowStockTitle = new System.Windows.Forms.Label();
            this.panelLowSearch = new System.Windows.Forms.Panel();
            this.txtLowStockSearch = new System.Windows.Forms.TextBox();
            this.lblLowStockSearch = new System.Windows.Forms.Label();
            this.panelLowAccent = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            this.panelNetToday.SuspendLayout();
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
            this.panelHeader.Controls.Add(this.btnRefreshDash);
            this.panelHeader.Controls.Add(this.lblLastRefresh);
            this.panelHeader.Controls.Add(this.lblHeaderDate);
            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.panelHeader.Size = new System.Drawing.Size(1224, 58);
            this.panelHeader.TabIndex = 0;
            // 
            // btnRefreshDash
            // 
            this.btnRefreshDash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.btnRefreshDash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshDash.FlatAppearance.BorderSize = 0;
            this.btnRefreshDash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshDash.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefreshDash.ForeColor = System.Drawing.Color.White;
            this.btnRefreshDash.Location = new System.Drawing.Point(20, 12);
            this.btnRefreshDash.Name = "btnRefreshDash";
            this.btnRefreshDash.Size = new System.Drawing.Size(110, 34);
            this.btnRefreshDash.TabIndex = 2;
            this.btnRefreshDash.Text = "تحديث (F5)";
            this.btnRefreshDash.UseVisualStyleBackColor = false;
            this.btnRefreshDash.Click += new System.EventHandler(this.btnRefreshDash_Click);
            // 
            // lblLastRefresh
            // 
            this.lblLastRefresh.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblLastRefresh.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.lblLastRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(200)))), ((int)(((byte)(220)))));
            this.lblLastRefresh.Location = new System.Drawing.Point(652, 0);
            this.lblLastRefresh.Name = "lblLastRefresh";
            this.lblLastRefresh.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblLastRefresh.Size = new System.Drawing.Size(372, 58);
            this.lblLastRefresh.TabIndex = 3;
            this.lblLastRefresh.Text = "آخر تحديث: —";
            this.lblLastRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHeaderDate
            // 
            this.lblHeaderDate.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeaderDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(200)))), ((int)(((byte)(220)))));
            this.lblHeaderDate.Location = new System.Drawing.Point(140, 10);
            this.lblHeaderDate.Name = "lblHeaderDate";
            this.lblHeaderDate.Size = new System.Drawing.Size(360, 38);
            this.lblHeaderDate.TabIndex = 1;
            this.lblHeaderDate.Text = "التاريخ";
            this.lblHeaderDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(1024, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblHeaderTitle.Size = new System.Drawing.Size(180, 58);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "لوحة التحكم";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelNetToday
            // 
            this.panelNetToday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.panelNetToday.Controls.Add(this.lblPeriodSummary);
            this.panelNetToday.Controls.Add(this.lblNetToday);
            this.panelNetToday.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelNetToday.Location = new System.Drawing.Point(0, 278);
            this.panelNetToday.Name = "panelNetToday";
            this.panelNetToday.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.panelNetToday.Size = new System.Drawing.Size(1224, 74);
            this.panelNetToday.TabIndex = 3;
            // 
            // lblNetToday
            // 
            this.lblNetToday.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNetToday.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold);
            this.lblNetToday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(230)))), ((int)(((byte)(180)))));
            this.lblNetToday.Location = new System.Drawing.Point(20, 0);
            this.lblNetToday.Name = "lblNetToday";
            this.lblNetToday.Size = new System.Drawing.Size(1184, 36);
            this.lblNetToday.TabIndex = 0;
            this.lblNetToday.Text = "صافي اليوم: —";
            this.lblNetToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPeriodSummary
            // 
            this.lblPeriodSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPeriodSummary.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold);
            this.lblPeriodSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(240)))));
            this.lblPeriodSummary.Location = new System.Drawing.Point(20, 36);
            this.lblPeriodSummary.Name = "lblPeriodSummary";
            this.lblPeriodSummary.Size = new System.Drawing.Size(1184, 38);
            this.lblPeriodSummary.TabIndex = 1;
            this.lblPeriodSummary.Text = "ملخص الفترة: جاري التحميل...";
            this.lblPeriodSummary.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.kpiRow.Padding = new System.Windows.Forms.Padding(16, 8, 16, 4);
            this.kpiRow.RowCount = 1;
            this.kpiRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kpiRow.Size = new System.Drawing.Size(1224, 220);
            this.kpiRow.TabIndex = 1;
            // 
            // panelSales
            // 
            this.panelSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.panelSales.Controls.Add(this.lblSalesToday);
            this.panelSales.Controls.Add(this.lblSalesTitle);
            this.panelSales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSales.Location = new System.Drawing.Point(978, 12);
            this.panelSales.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.panelSales.Name = "panelSales";
            this.panelSales.Size = new System.Drawing.Size(222, 200);
            this.panelSales.TabIndex = 0;
            this.panelSales.Click += new System.EventHandler(this.panelSales_Click);
            // 
            // lblSalesToday
            // 
            this.lblSalesToday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblSalesToday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalesToday.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Bold);
            this.lblSalesToday.ForeColor = System.Drawing.Color.White;
            this.lblSalesToday.Location = new System.Drawing.Point(0, 40);
            this.lblSalesToday.Name = "lblSalesToday";
            this.lblSalesToday.Size = new System.Drawing.Size(222, 160);
            this.lblSalesToday.TabIndex = 1;
            this.lblSalesToday.Text = "0.00";
            this.lblSalesToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSalesToday.Click += new System.EventHandler(this.panelSales_Click);
            // 
            // lblSalesTitle
            // 
            this.lblSalesTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblSalesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSalesTitle.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold);
            this.lblSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblSalesTitle.Location = new System.Drawing.Point(0, 0);
            this.lblSalesTitle.Name = "lblSalesTitle";
            this.lblSalesTitle.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblSalesTitle.Size = new System.Drawing.Size(222, 40);
            this.lblSalesTitle.TabIndex = 0;
            this.lblSalesTitle.Text = "مبيعات اليوم";
            this.lblSalesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSalesTitle.Click += new System.EventHandler(this.panelSales_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(140)))));
            this.panel2.Controls.Add(this.lblTotalFatora);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(740, 12);
            this.panel2.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(222, 200);
            this.panel2.TabIndex = 1;
            this.panel2.Click += new System.EventHandler(this.panelFatora_Click);
            // 
            // lblTotalFatora
            // 
            this.lblTotalFatora.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblTotalFatora.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalFatora.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalFatora.ForeColor = System.Drawing.Color.White;
            this.lblTotalFatora.Location = new System.Drawing.Point(0, 40);
            this.lblTotalFatora.Name = "lblTotalFatora";
            this.lblTotalFatora.Size = new System.Drawing.Size(222, 160);
            this.lblTotalFatora.TabIndex = 1;
            this.lblTotalFatora.Text = "0";
            this.lblTotalFatora.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotalFatora.Click += new System.EventHandler(this.panelFatora_Click);
            // 
            // label2
            // 
            this.label2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.label2.Size = new System.Drawing.Size(222, 40);
            this.label2.TabIndex = 0;
            this.label2.Text = "عدد الفواتير";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.panelFatora_Click);
            // 
            // panelExpenses
            // 
            this.panelExpenses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.panelExpenses.Controls.Add(this.lblExpensesToday);
            this.panelExpenses.Controls.Add(this.lblExpensesTitle);
            this.panelExpenses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelExpenses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelExpenses.Location = new System.Drawing.Point(502, 12);
            this.panelExpenses.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.panelExpenses.Name = "panelExpenses";
            this.panelExpenses.Size = new System.Drawing.Size(222, 200);
            this.panelExpenses.TabIndex = 2;
            this.panelExpenses.Click += new System.EventHandler(this.panelExpenses_Click);
            // 
            // lblExpensesToday
            // 
            this.lblExpensesToday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblExpensesToday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExpensesToday.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Bold);
            this.lblExpensesToday.ForeColor = System.Drawing.Color.White;
            this.lblExpensesToday.Location = new System.Drawing.Point(0, 40);
            this.lblExpensesToday.Name = "lblExpensesToday";
            this.lblExpensesToday.Size = new System.Drawing.Size(222, 160);
            this.lblExpensesToday.TabIndex = 1;
            this.lblExpensesToday.Text = "0.00";
            this.lblExpensesToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblExpensesToday.Click += new System.EventHandler(this.panelExpenses_Click);
            // 
            // lblExpensesTitle
            // 
            this.lblExpensesTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblExpensesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblExpensesTitle.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold);
            this.lblExpensesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblExpensesTitle.Location = new System.Drawing.Point(0, 0);
            this.lblExpensesTitle.Name = "lblExpensesTitle";
            this.lblExpensesTitle.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblExpensesTitle.Size = new System.Drawing.Size(222, 40);
            this.lblExpensesTitle.TabIndex = 0;
            this.lblExpensesTitle.Text = "مصروفات اليوم";
            this.lblExpensesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblExpensesTitle.Click += new System.EventHandler(this.panelExpenses_Click);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(98)))), ((int)(((byte)(108)))));
            this.panel4.Controls.Add(this.lblTotalClients);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(264, 12);
            this.panel4.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(222, 200);
            this.panel4.TabIndex = 3;
            this.panel4.Click += new System.EventHandler(this.panelClients_Click);
            // 
            // lblTotalClients
            // 
            this.lblTotalClients.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblTotalClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalClients.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalClients.ForeColor = System.Drawing.Color.White;
            this.lblTotalClients.Location = new System.Drawing.Point(0, 40);
            this.lblTotalClients.Name = "lblTotalClients";
            this.lblTotalClients.Size = new System.Drawing.Size(222, 160);
            this.lblTotalClients.TabIndex = 1;
            this.lblTotalClients.Text = "0";
            this.lblTotalClients.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotalClients.Click += new System.EventHandler(this.panelClients_Click);
            // 
            // label4
            // 
            this.label4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label4.Dock = System.Windows.Forms.DockStyle.Top;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.label4.Size = new System.Drawing.Size(222, 40);
            this.label4.TabIndex = 0;
            this.label4.Text = "عدد العملاء";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label4.Click += new System.EventHandler(this.panelClients_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.panel3.Controls.Add(this.lblTotalProducts);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(24, 12);
            this.panel3.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(224, 200);
            this.panel3.TabIndex = 4;
            this.panel3.Click += new System.EventHandler(this.panelProducts_Click);
            // 
            // lblTotalProducts
            // 
            this.lblTotalProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblTotalProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalProducts.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalProducts.ForeColor = System.Drawing.Color.White;
            this.lblTotalProducts.Location = new System.Drawing.Point(0, 40);
            this.lblTotalProducts.Name = "lblTotalProducts";
            this.lblTotalProducts.Size = new System.Drawing.Size(224, 160);
            this.lblTotalProducts.TabIndex = 1;
            this.lblTotalProducts.Text = "0";
            this.lblTotalProducts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotalProducts.Click += new System.EventHandler(this.panelProducts_Click);
            // 
            // label3
            // 
            this.label3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.label3.Size = new System.Drawing.Size(224, 40);
            this.label3.TabIndex = 0;
            this.label3.Text = "عدد المنتجات";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Click += new System.EventHandler(this.panelProducts_Click);
            // 
            // panelLowStock
            // 
            this.panelLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.panelLowStock.Controls.Add(this.panelLowShell);
            this.panelLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLowStock.Location = new System.Drawing.Point(0, 314);
            this.panelLowStock.Name = "panelLowStock";
            this.panelLowStock.Padding = new System.Windows.Forms.Padding(16, 14, 16, 10);
            this.panelLowStock.Size = new System.Drawing.Size(1224, 334);
            this.panelLowStock.TabIndex = 2;
            // 
            // panelLowShell
            // 
            this.panelLowShell.BackColor = System.Drawing.Color.White;
            this.panelLowShell.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLowShell.Controls.Add(this.lblEmptyLowStock);
            this.panelLowShell.Controls.Add(this.dgvLowStock);
            this.panelLowShell.Controls.Add(this.panelLowHeader);
            this.panelLowShell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLowShell.Location = new System.Drawing.Point(16, 14);
            this.panelLowShell.Name = "panelLowShell";
            this.panelLowShell.Size = new System.Drawing.Size(1192, 310);
            this.panelLowShell.TabIndex = 0;
            // 
            // lblEmptyLowStock
            // 
            this.lblEmptyLowStock.BackColor = System.Drawing.Color.White;
            this.lblEmptyLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyLowStock.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Bold);
            this.lblEmptyLowStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.lblEmptyLowStock.Location = new System.Drawing.Point(0, 42);
            this.lblEmptyLowStock.Name = "lblEmptyLowStock";
            this.lblEmptyLowStock.Size = new System.Drawing.Size(1190, 266);
            this.lblEmptyLowStock.TabIndex = 2;
            this.lblEmptyLowStock.Text = "لا يوجد نقص مخزون";
            this.lblEmptyLowStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmptyLowStock.Visible = false;
            // 
            // dgvLowStock
            // 
            this.dgvLowStock.AllowUserToAddRows = false;
            this.dgvLowStock.AllowUserToDeleteRows = false;
            this.dgvLowStock.AllowUserToResizeRows = false;
            this.dgvLowStock.AutoGenerateColumns = false;
            this.dgvLowStock.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBarcode,
            this.colName,
            this.colFatora,
            this.colQty,
            this.colMinQty,
            this.colEdit});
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
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 10.86792F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLowStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLowStock.ColumnHeadersHeight = 36;
            this.dgvLowStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 10.86792F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            this.dgvLowStock.Size = new System.Drawing.Size(1190, 266);
            this.dgvLowStock.TabIndex = 1;
            this.dgvLowStock.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLowStock_CellContentClick);
            this.dgvLowStock.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLowStock_CellDoubleClick);
            this.dgvLowStock.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvLowStock_CellFormatting);
            // 
            // colBarcode
            // 
            this.colBarcode.DataPropertyName = "Barcode";
            this.colBarcode.HeaderText = "كود الصنف";
            this.colBarcode.Name = "Barcode";
            this.colBarcode.ReadOnly = true;
            this.colBarcode.Width = 140;
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Name";
            this.colName.HeaderText = "اسم الصنف";
            this.colName.Name = "Name";
            this.colName.ReadOnly = true;
            this.colName.Width = 320;
            // 
            // colFatora
            // 
            this.colFatora.DataPropertyName = "Fatora";
            this.colFatora.HeaderText = "الفاتورة";
            this.colFatora.Name = "Fatora";
            this.colFatora.ReadOnly = true;
            this.colFatora.Width = 150;
            // 
            // colQty
            // 
            this.colQty.DataPropertyName = "Qty";
            this.colQty.HeaderText = "الكمية";
            this.colQty.Name = "Qty";
            this.colQty.ReadOnly = true;
            this.colQty.Width = 120;
            // 
            // colMinQty
            // 
            this.colMinQty.DataPropertyName = "MinQty";
            this.colMinQty.HeaderText = "الحد الأدنى";
            this.colMinQty.Name = "MinQty";
            this.colMinQty.ReadOnly = true;
            this.colMinQty.Width = 140;
            // 
            // colEdit
            // 
            this.colEdit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colEdit.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colEdit.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(140)))));
            this.colEdit.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.colEdit.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(110)))), ((int)(((byte)(160)))));
            this.colEdit.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.colEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colEdit.HeaderText = "تعديل";
            this.colEdit.MinimumWidth = 80;
            this.colEdit.Name = "colEdit";
            this.colEdit.Text = "تعديل";
            this.colEdit.UseColumnTextForButtonValue = true;
            this.colEdit.Width = 90;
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
            this.lblLowStockTitle.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold);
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
            this.txtLowStockSearch.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.txtLowStockSearch.Location = new System.Drawing.Point(8, 6);
            this.txtLowStockSearch.Name = "txtLowStockSearch";
            this.txtLowStockSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtLowStockSearch.Size = new System.Drawing.Size(454, 26);
            this.txtLowStockSearch.TabIndex = 0;
            this.txtLowStockSearch.TextChanged += new System.EventHandler(this.txtLowStockSearch_TextChanged);
            // 
            // lblLowStockSearch
            // 
            this.lblLowStockSearch.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblLowStockSearch.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.lblLowStockSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.lblLowStockSearch.Location = new System.Drawing.Point(462, 6);
            this.lblLowStockSearch.Name = "lblLowStockSearch";
            this.lblLowStockSearch.Size = new System.Drawing.Size(100, 30);
            this.lblLowStockSearch.TabIndex = 1;
            this.lblLowStockSearch.Text = "بحث كود/اسم/فاتورة";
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
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1224, 648);
            this.Controls.Add(this.panelLowStock);
            this.Controls.Add(this.panelNetToday);
            this.Controls.Add(this.kpiRow);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Century Gothic", 10.86792F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Dashboard";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "لوحة التحكم | F5 تحديث";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.Enter += new System.EventHandler(this.Dashboard_Enter);
            this.panelHeader.ResumeLayout(false);
            this.panelNetToday.ResumeLayout(false);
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
        private System.Windows.Forms.Button btnRefreshDash;
        private System.Windows.Forms.Label lblLastRefresh;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderDate;
        private System.Windows.Forms.Panel panelNetToday;
        private System.Windows.Forms.Label lblNetToday;
        private System.Windows.Forms.Label lblPeriodSummary;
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
        private System.Windows.Forms.Label lblEmptyLowStock;
        private System.Windows.Forms.DataGridView dgvLowStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFatora;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMinQty;
        private System.Windows.Forms.DataGridViewButtonColumn colEdit;
        private System.Windows.Forms.Panel panelLowHeader;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.Panel panelLowAccent;
    }
}
