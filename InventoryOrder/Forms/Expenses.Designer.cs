namespace InventoryOrder.Forms
{
    partial class Expenses
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabExpenses = new System.Windows.Forms.TabControl();
            this.tabAdd = new System.Windows.Forms.TabPage();
            this.groupAdd = new System.Windows.Forms.GroupBox();
            this.btnClearAdd = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.dtAddDate = new System.Windows.Forms.DateTimePicker();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.lblAddDate = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.tabSearch = new System.Windows.Forms.TabPage();
            this.dgvSearch = new System.Windows.Forms.DataGridView();
            this.colSearchNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchAddedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.lblSearchTotalCaption = new System.Windows.Forms.Label();
            this.lblSearchTotal = new System.Windows.Forms.Label();
            this.btnExportSearch = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dtSearchDate = new System.Windows.Forms.DateTimePicker();
            this.lblSearchDate = new System.Windows.Forms.Label();
            this.tabSum = new System.Windows.Forms.TabPage();
            this.dgvSum = new System.Windows.Forms.DataGridView();
            this.colSumNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSumId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSumName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSumPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSumDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSumNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSumAddedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelSum = new System.Windows.Forms.Panel();
            this.lblSumTotalCaption = new System.Windows.Forms.Label();
            this.lblSumTotal = new System.Windows.Forms.Label();
            this.btnExportSum = new System.Windows.Forms.Button();
            this.btnSumSearch = new System.Windows.Forms.Button();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabExpenses.SuspendLayout();
            this.tabAdd.SuspendLayout();
            this.groupAdd.SuspendLayout();
            this.tabSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSearch)).BeginInit();
            this.panelSearch.SuspendLayout();
            this.tabSum.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSum)).BeginInit();
            this.panelSum.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabExpenses
            // 
            this.tabExpenses.Controls.Add(this.tabAdd);
            this.tabExpenses.Controls.Add(this.tabSearch);
            this.tabExpenses.Controls.Add(this.tabSum);
            this.tabExpenses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabExpenses.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tabExpenses.Location = new System.Drawing.Point(0, 45);
            this.tabExpenses.Margin = new System.Windows.Forms.Padding(2);
            this.tabExpenses.Name = "tabExpenses";
            this.tabExpenses.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabExpenses.RightToLeftLayout = true;
            this.tabExpenses.SelectedIndex = 0;
            this.tabExpenses.Size = new System.Drawing.Size(1018, 547);
            this.tabExpenses.TabIndex = 0;
            this.tabExpenses.SelectedIndexChanged += new System.EventHandler(this.tabExpenses_SelectedIndexChanged);
            // 
            // tabAdd
            // 
            this.tabAdd.BackColor = System.Drawing.Color.White;
            this.tabAdd.Controls.Add(this.groupAdd);
            this.tabAdd.Location = new System.Drawing.Point(4, 34);
            this.tabAdd.Margin = new System.Windows.Forms.Padding(2);
            this.tabAdd.Name = "tabAdd";
            this.tabAdd.Padding = new System.Windows.Forms.Padding(2);
            this.tabAdd.Size = new System.Drawing.Size(1010, 509);
            this.tabAdd.TabIndex = 0;
            this.tabAdd.Text = "إضافة";
            // 
            // groupAdd
            // 
            this.groupAdd.Controls.Add(this.btnClearAdd);
            this.groupAdd.Controls.Add(this.btnAdd);
            this.groupAdd.Controls.Add(this.txtNotes);
            this.groupAdd.Controls.Add(this.dtAddDate);
            this.groupAdd.Controls.Add(this.txtPrice);
            this.groupAdd.Controls.Add(this.txtName);
            this.groupAdd.Controls.Add(this.lblNotes);
            this.groupAdd.Controls.Add(this.lblAddDate);
            this.groupAdd.Controls.Add(this.lblPrice);
            this.groupAdd.Controls.Add(this.lblName);
            this.groupAdd.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.groupAdd.Location = new System.Drawing.Point(97, 41);
            this.groupAdd.Margin = new System.Windows.Forms.Padding(2);
            this.groupAdd.Name = "groupAdd";
            this.groupAdd.Padding = new System.Windows.Forms.Padding(2);
            this.groupAdd.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupAdd.Size = new System.Drawing.Size(820, 390);
            this.groupAdd.TabIndex = 0;
            this.groupAdd.TabStop = false;
            this.groupAdd.Text = "إضافة مصروف جديد";
            // 
            // btnClearAdd
            // 
            this.btnClearAdd.BackColor = System.Drawing.Color.Maroon;
            this.btnClearAdd.FlatAppearance.BorderSize = 0;
            this.btnClearAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAdd.ForeColor = System.Drawing.Color.White;
            this.btnClearAdd.Location = new System.Drawing.Point(75, 325);
            this.btnClearAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnClearAdd.Name = "btnClearAdd";
            this.btnClearAdd.Size = new System.Drawing.Size(105, 37);
            this.btnClearAdd.TabIndex = 9;
            this.btnClearAdd.Text = "مسح";
            this.btnClearAdd.UseVisualStyleBackColor = false;
            this.btnClearAdd.Click += new System.EventHandler(this.btnClearAdd_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(210, 325);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 37);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "حفظ";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtNotes.Location = new System.Drawing.Point(60, 195);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(2);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(501, 106);
            this.txtNotes.TabIndex = 7;
            // 
            // dtAddDate
            // 
            this.dtAddDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.dtAddDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtAddDate.Location = new System.Drawing.Point(60, 146);
            this.dtAddDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtAddDate.Name = "dtAddDate";
            this.dtAddDate.Size = new System.Drawing.Size(501, 32);
            this.dtAddDate.TabIndex = 5;
            // 
            // txtPrice
            // 
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtPrice.Location = new System.Drawing.Point(60, 98);
            this.txtPrice.Margin = new System.Windows.Forms.Padding(2);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(501, 32);
            this.txtPrice.TabIndex = 3;
            this.txtPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPrice_KeyPress);
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtName.Location = new System.Drawing.Point(60, 49);
            this.txtName.Margin = new System.Windows.Forms.Padding(2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(501, 32);
            this.txtName.TabIndex = 1;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(580, 194);
            this.lblNotes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(101, 30);
            this.lblNotes.TabIndex = 6;
            this.lblNotes.Text = "ملاحظات:";
            // 
            // lblAddDate
            // 
            this.lblAddDate.AutoSize = true;
            this.lblAddDate.Location = new System.Drawing.Point(573, 146);
            this.lblAddDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddDate.Name = "lblAddDate";
            this.lblAddDate.Size = new System.Drawing.Size(75, 30);
            this.lblAddDate.TabIndex = 4;
            this.lblAddDate.Text = "التاريخ:";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(577, 97);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(71, 30);
            this.lblPrice.TabIndex = 2;
            this.lblPrice.Text = "السعر:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(580, 51);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(68, 30);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "الاسم:";
            // 
            // tabSearch
            // 
            this.tabSearch.BackColor = System.Drawing.Color.White;
            this.tabSearch.Controls.Add(this.dgvSearch);
            this.tabSearch.Controls.Add(this.panelSearch);
            this.tabSearch.Location = new System.Drawing.Point(4, 34);
            this.tabSearch.Margin = new System.Windows.Forms.Padding(2);
            this.tabSearch.Name = "tabSearch";
            this.tabSearch.Padding = new System.Windows.Forms.Padding(2);
            this.tabSearch.Size = new System.Drawing.Size(1010, 509);
            this.tabSearch.TabIndex = 1;
            this.tabSearch.Text = "بحث";
            // 
            // dgvSearch
            // 
            this.dgvSearch.AllowUserToAddRows = false;
            this.dgvSearch.AllowUserToDeleteRows = false;
            this.dgvSearch.BackgroundColor = System.Drawing.Color.White;
            this.dgvSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSearch.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSearchNo,
            this.colSearchId,
            this.colSearchName,
            this.colSearchPrice,
            this.colSearchDate,
            this.colSearchNotes,
            this.colSearchAddedBy});
            this.dgvSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSearch.EnableHeadersVisualStyles = false;
            this.dgvSearch.Location = new System.Drawing.Point(2, 84);
            this.dgvSearch.Margin = new System.Windows.Forms.Padding(2);
            this.dgvSearch.Name = "dgvSearch";
            this.dgvSearch.ReadOnly = true;
            this.dgvSearch.RowHeadersWidth = 45;
            this.dgvSearch.RowTemplate.Height = 32;
            this.dgvSearch.Size = new System.Drawing.Size(1006, 423);
            this.dgvSearch.TabIndex = 1;
            // 
            // colSearchNo
            // 
            this.colSearchNo.HeaderText = "م";
            this.colSearchNo.MinimumWidth = 6;
            this.colSearchNo.Name = "colSearchNo";
            this.colSearchNo.ReadOnly = true;
            this.colSearchNo.Width = 50;
            // 
            // colSearchId
            // 
            this.colSearchId.HeaderText = "الرقم";
            this.colSearchId.MinimumWidth = 6;
            this.colSearchId.Name = "colSearchId";
            this.colSearchId.ReadOnly = true;
            this.colSearchId.Visible = false;
            this.colSearchId.Width = 115;
            // 
            // colSearchName
            // 
            this.colSearchName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSearchName.DefaultCellStyle = dataGridViewCellStyle1;
            this.colSearchName.HeaderText = "الاسم";
            this.colSearchName.MinimumWidth = 6;
            this.colSearchName.Name = "colSearchName";
            this.colSearchName.ReadOnly = true;
            // 
            // colSearchPrice
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSearchPrice.DefaultCellStyle = dataGridViewCellStyle2;
            this.colSearchPrice.HeaderText = "السعر";
            this.colSearchPrice.MinimumWidth = 6;
            this.colSearchPrice.Name = "colSearchPrice";
            this.colSearchPrice.ReadOnly = true;
            this.colSearchPrice.Width = 120;
            // 
            // colSearchDate
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSearchDate.DefaultCellStyle = dataGridViewCellStyle3;
            this.colSearchDate.HeaderText = "التاريخ";
            this.colSearchDate.MinimumWidth = 6;
            this.colSearchDate.Name = "colSearchDate";
            this.colSearchDate.ReadOnly = true;
            this.colSearchDate.Width = 110;
            // 
            // colSearchNotes
            // 
            this.colSearchNotes.HeaderText = "ملاحظات";
            this.colSearchNotes.MinimumWidth = 6;
            this.colSearchNotes.Name = "colSearchNotes";
            this.colSearchNotes.ReadOnly = true;
            this.colSearchNotes.Width = 220;
            // 
            // colSearchAddedBy
            // 
            this.colSearchAddedBy.HeaderText = "أضيف بواسطة";
            this.colSearchAddedBy.MinimumWidth = 6;
            this.colSearchAddedBy.Name = "colSearchAddedBy";
            this.colSearchAddedBy.ReadOnly = true;
            this.colSearchAddedBy.Width = 180;
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.lblSearchTotalCaption);
            this.panelSearch.Controls.Add(this.lblSearchTotal);
            this.panelSearch.Controls.Add(this.btnExportSearch);
            this.panelSearch.Controls.Add(this.btnShowAll);
            this.panelSearch.Controls.Add(this.btnSearch);
            this.panelSearch.Controls.Add(this.dtSearchDate);
            this.panelSearch.Controls.Add(this.lblSearchDate);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(2, 2);
            this.panelSearch.Margin = new System.Windows.Forms.Padding(2);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(1006, 82);
            this.panelSearch.TabIndex = 0;
            // 
            // lblSearchTotalCaption
            // 
            this.lblSearchTotalCaption.AutoSize = true;
            this.lblSearchTotalCaption.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSearchTotalCaption.Location = new System.Drawing.Point(52, 13);
            this.lblSearchTotalCaption.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchTotalCaption.Name = "lblSearchTotalCaption";
            this.lblSearchTotalCaption.Size = new System.Drawing.Size(129, 25);
            this.lblSearchTotalCaption.TabIndex = 5;
            this.lblSearchTotalCaption.Text = "الإجمالي (جنيه)";
            // 
            // lblSearchTotal
            // 
            this.lblSearchTotal.AutoSize = true;
            this.lblSearchTotal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblSearchTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblSearchTotal.Location = new System.Drawing.Point(62, 38);
            this.lblSearchTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchTotal.Name = "lblSearchTotal";
            this.lblSearchTotal.Size = new System.Drawing.Size(108, 35);
            this.lblSearchTotal.TabIndex = 4;
            this.lblSearchTotal.Text = "0.00 ج.م";
            this.lblSearchTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnExportSearch
            // 
            this.btnExportSearch.BackColor = System.Drawing.Color.White;
            this.btnExportSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportSearch.FlatAppearance.BorderSize = 0;
            this.btnExportSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportSearch.Location = new System.Drawing.Point(270, 15);
            this.btnExportSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnExportSearch.Name = "btnExportSearch";
            this.btnExportSearch.Size = new System.Drawing.Size(102, 56);
            this.btnExportSearch.TabIndex = 4;
            this.btnExportSearch.UseVisualStyleBackColor = false;
            this.btnExportSearch.Click += new System.EventHandler(this.btnExportSearch_Click);
            // 
            // btnShowAll
            // 
            this.btnShowAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.btnShowAll.FlatAppearance.BorderSize = 0;
            this.btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAll.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnShowAll.ForeColor = System.Drawing.Color.White;
            this.btnShowAll.Location = new System.Drawing.Point(444, 20);
            this.btnShowAll.Margin = new System.Windows.Forms.Padding(2);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(130, 42);
            this.btnShowAll.TabIndex = 3;
            this.btnShowAll.Text = "عرض الكل";
            this.btnShowAll.UseVisualStyleBackColor = false;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(588, 20);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(131, 42);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "بحث باليوم";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dtSearchDate
            // 
            this.dtSearchDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.dtSearchDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtSearchDate.Location = new System.Drawing.Point(751, 25);
            this.dtSearchDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtSearchDate.Name = "dtSearchDate";
            this.dtSearchDate.Size = new System.Drawing.Size(151, 32);
            this.dtSearchDate.TabIndex = 1;
            // 
            // lblSearchDate
            // 
            this.lblSearchDate.AutoSize = true;
            this.lblSearchDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSearchDate.Location = new System.Drawing.Point(916, 28);
            this.lblSearchDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchDate.Name = "lblSearchDate";
            this.lblSearchDate.Size = new System.Drawing.Size(65, 25);
            this.lblSearchDate.TabIndex = 0;
            this.lblSearchDate.Text = "التاريخ:";
            // 
            // tabSum
            // 
            this.tabSum.BackColor = System.Drawing.Color.White;
            this.tabSum.Controls.Add(this.dgvSum);
            this.tabSum.Controls.Add(this.panelSum);
            this.tabSum.Location = new System.Drawing.Point(4, 34);
            this.tabSum.Margin = new System.Windows.Forms.Padding(2);
            this.tabSum.Name = "tabSum";
            this.tabSum.Size = new System.Drawing.Size(1010, 509);
            this.tabSum.TabIndex = 2;
            this.tabSum.Text = "مجموع حسب المدة";
            // 
            // dgvSum
            // 
            this.dgvSum.AllowUserToAddRows = false;
            this.dgvSum.AllowUserToDeleteRows = false;
            this.dgvSum.BackgroundColor = System.Drawing.Color.White;
            this.dgvSum.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSum.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSumNo,
            this.colSumId,
            this.colSumName,
            this.colSumPrice,
            this.colSumDate,
            this.colSumNotes,
            this.colSumAddedBy});
            this.dgvSum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSum.EnableHeadersVisualStyles = false;
            this.dgvSum.Location = new System.Drawing.Point(0, 81);
            this.dgvSum.Margin = new System.Windows.Forms.Padding(2);
            this.dgvSum.Name = "dgvSum";
            this.dgvSum.ReadOnly = true;
            this.dgvSum.RowHeadersWidth = 45;
            this.dgvSum.RowTemplate.Height = 32;
            this.dgvSum.Size = new System.Drawing.Size(1010, 428);
            this.dgvSum.TabIndex = 1;
            // 
            // colSumNo
            // 
            this.colSumNo.HeaderText = "م";
            this.colSumNo.MinimumWidth = 6;
            this.colSumNo.Name = "colSumNo";
            this.colSumNo.ReadOnly = true;
            this.colSumNo.Width = 50;
            // 
            // colSumId
            // 
            this.colSumId.HeaderText = "الرقم";
            this.colSumId.MinimumWidth = 6;
            this.colSumId.Name = "colSumId";
            this.colSumId.ReadOnly = true;
            this.colSumId.Visible = false;
            this.colSumId.Width = 115;
            // 
            // colSumName
            // 
            this.colSumName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSumName.DefaultCellStyle = dataGridViewCellStyle4;
            this.colSumName.HeaderText = "الاسم";
            this.colSumName.MinimumWidth = 6;
            this.colSumName.Name = "colSumName";
            this.colSumName.ReadOnly = true;
            // 
            // colSumPrice
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSumPrice.DefaultCellStyle = dataGridViewCellStyle5;
            this.colSumPrice.HeaderText = "السعر";
            this.colSumPrice.MinimumWidth = 6;
            this.colSumPrice.Name = "colSumPrice";
            this.colSumPrice.ReadOnly = true;
            this.colSumPrice.Width = 120;
            // 
            // colSumDate
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSumDate.DefaultCellStyle = dataGridViewCellStyle6;
            this.colSumDate.HeaderText = "التاريخ";
            this.colSumDate.MinimumWidth = 6;
            this.colSumDate.Name = "colSumDate";
            this.colSumDate.ReadOnly = true;
            this.colSumDate.Width = 110;
            // 
            // colSumNotes
            // 
            this.colSumNotes.HeaderText = "ملاحظات";
            this.colSumNotes.MinimumWidth = 6;
            this.colSumNotes.Name = "colSumNotes";
            this.colSumNotes.ReadOnly = true;
            this.colSumNotes.Width = 220;
            // 
            // colSumAddedBy
            // 
            this.colSumAddedBy.HeaderText = "أضيف بواسطة";
            this.colSumAddedBy.MinimumWidth = 6;
            this.colSumAddedBy.Name = "colSumAddedBy";
            this.colSumAddedBy.ReadOnly = true;
            this.colSumAddedBy.Width = 140;
            // 
            // panelSum
            // 
            this.panelSum.Controls.Add(this.lblSumTotalCaption);
            this.panelSum.Controls.Add(this.lblSumTotal);
            this.panelSum.Controls.Add(this.btnExportSum);
            this.panelSum.Controls.Add(this.btnSumSearch);
            this.panelSum.Controls.Add(this.dtTo);
            this.panelSum.Controls.Add(this.dtFrom);
            this.panelSum.Controls.Add(this.lblTo);
            this.panelSum.Controls.Add(this.lblFrom);
            this.panelSum.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSum.Location = new System.Drawing.Point(0, 0);
            this.panelSum.Margin = new System.Windows.Forms.Padding(2);
            this.panelSum.Name = "panelSum";
            this.panelSum.Size = new System.Drawing.Size(1010, 81);
            this.panelSum.TabIndex = 0;
            // 
            // lblSumTotalCaption
            // 
            this.lblSumTotalCaption.AutoSize = true;
            this.lblSumTotalCaption.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSumTotalCaption.Location = new System.Drawing.Point(15, 12);
            this.lblSumTotalCaption.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSumTotalCaption.Name = "lblSumTotalCaption";
            this.lblSumTotalCaption.Size = new System.Drawing.Size(129, 25);
            this.lblSumTotalCaption.TabIndex = 7;
            this.lblSumTotalCaption.Text = "الإجمالي (جنيه)";
            // 
            // lblSumTotal
            // 
            this.lblSumTotal.AutoSize = true;
            this.lblSumTotal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblSumTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblSumTotal.Location = new System.Drawing.Point(8, 38);
            this.lblSumTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSumTotal.Name = "lblSumTotal";
            this.lblSumTotal.Size = new System.Drawing.Size(108, 35);
            this.lblSumTotal.TabIndex = 6;
            this.lblSumTotal.Text = "0.00 ج.م";
            this.lblSumTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnExportSum
            // 
            this.btnExportSum.BackColor = System.Drawing.Color.White;
            this.btnExportSum.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportSum.FlatAppearance.BorderSize = 0;
            this.btnExportSum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportSum.Location = new System.Drawing.Point(150, 14);
            this.btnExportSum.Margin = new System.Windows.Forms.Padding(2);
            this.btnExportSum.Name = "btnExportSum";
            this.btnExportSum.Size = new System.Drawing.Size(56, 56);
            this.btnExportSum.TabIndex = 5;
            this.btnExportSum.UseVisualStyleBackColor = false;
            this.btnExportSum.Click += new System.EventHandler(this.btnExportSum_Click);
            // 
            // btnSumSearch
            // 
            this.btnSumSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.btnSumSearch.FlatAppearance.BorderSize = 0;
            this.btnSumSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSumSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnSumSearch.ForeColor = System.Drawing.Color.White;
            this.btnSumSearch.Location = new System.Drawing.Point(248, 23);
            this.btnSumSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSumSearch.Name = "btnSumSearch";
            this.btnSumSearch.Size = new System.Drawing.Size(90, 34);
            this.btnSumSearch.TabIndex = 4;
            this.btnSumSearch.Text = "بحث";
            this.btnSumSearch.UseVisualStyleBackColor = false;
            this.btnSumSearch.Click += new System.EventHandler(this.btnSumSearch_Click);
            // 
            // dtTo
            // 
            this.dtTo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.Location = new System.Drawing.Point(352, 26);
            this.dtTo.Margin = new System.Windows.Forms.Padding(2);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(106, 30);
            this.dtTo.TabIndex = 3;
            // 
            // dtFrom
            // 
            this.dtFrom.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFrom.Location = new System.Drawing.Point(495, 26);
            this.dtFrom.Margin = new System.Windows.Forms.Padding(2);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(106, 30);
            this.dtFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTo.Location = new System.Drawing.Point(461, 28);
            this.lblTo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(39, 25);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "إلى";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblFrom.Location = new System.Drawing.Point(608, 28);
            this.lblFrom.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(36, 25);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "من";
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(2);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1018, 45);
            this.panelTop.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Maroon;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(9, 6);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(68, 31);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1018, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "المصروفات";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Expenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1018, 592);
            this.Controls.Add(this.tabExpenses);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Expenses";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "المصروفات (F1)";
            this.tabExpenses.ResumeLayout(false);
            this.tabAdd.ResumeLayout(false);
            this.groupAdd.ResumeLayout(false);
            this.groupAdd.PerformLayout();
            this.tabSearch.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSearch)).EndInit();
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.tabSum.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSum)).EndInit();
            this.panelSum.ResumeLayout(false);
            this.panelSum.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabExpenses;
        private System.Windows.Forms.TabPage tabAdd;
        private System.Windows.Forms.TabPage tabSearch;
        private System.Windows.Forms.TabPage tabSum;
        private System.Windows.Forms.GroupBox groupAdd;
        private System.Windows.Forms.Button btnClearAdd;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DateTimePicker dtAddDate;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label lblAddDate;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.DataGridView dgvSearch;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Label lblSearchTotalCaption;
        private System.Windows.Forms.Label lblSearchTotal;
        private System.Windows.Forms.Button btnExportSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DateTimePicker dtSearchDate;
        private System.Windows.Forms.Label lblSearchDate;
        private System.Windows.Forms.DataGridView dgvSum;
        private System.Windows.Forms.Panel panelSum;
        private System.Windows.Forms.Label lblSumTotalCaption;
        private System.Windows.Forms.Label lblSumTotal;
        private System.Windows.Forms.Button btnExportSum;
        private System.Windows.Forms.Button btnSumSearch;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSumNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSumId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSumName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSumPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSumDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSumNotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSumAddedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchNotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchAddedBy;
    }
}
