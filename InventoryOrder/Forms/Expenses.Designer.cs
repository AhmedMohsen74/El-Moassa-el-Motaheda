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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.btnCancelEdit = new System.Windows.Forms.Button();
            this.tabSearch = new System.Windows.Forms.TabPage();
            this.dgvSearch = new System.Windows.Forms.DataGridView();
            this.colSearchNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchAddedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSearchEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colSearchDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.lblSearchCount = new System.Windows.Forms.Label();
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
            this.colSumCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSumPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSumDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSumNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSumAddedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSumEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colSumDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panelSum = new System.Windows.Forms.Panel();
            this.lblSumCount = new System.Windows.Forms.Label();
            this.lblSumTotalCaption = new System.Windows.Forms.Label();
            this.lblSumTotal = new System.Windows.Forms.Label();
            this.btnExportSum = new System.Windows.Forms.Button();
            this.btnSumSearch = new System.Windows.Forms.Button();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.toolTipExpenses = new System.Windows.Forms.ToolTip(this.components);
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
            this.tabExpenses.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.tabExpenses.Location = new System.Drawing.Point(0, 45);
            this.tabExpenses.Margin = new System.Windows.Forms.Padding(2);
            this.tabExpenses.Name = "tabExpenses";
            this.tabExpenses.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabExpenses.RightToLeftLayout = true;
            this.tabExpenses.SelectedIndex = 0;
            this.tabExpenses.Size = new System.Drawing.Size(1250, 675);
            this.tabExpenses.TabIndex = 0;
            this.tabExpenses.SelectedIndexChanged += new System.EventHandler(this.tabExpenses_SelectedIndexChanged);
            // 
            // tabAdd
            // 
            this.tabAdd.BackColor = System.Drawing.Color.White;
            this.tabAdd.Controls.Add(this.groupAdd);
            this.tabAdd.Location = new System.Drawing.Point(4, 32);
            this.tabAdd.Margin = new System.Windows.Forms.Padding(2);
            this.tabAdd.Name = "tabAdd";
            this.tabAdd.Padding = new System.Windows.Forms.Padding(2);
            this.tabAdd.Size = new System.Drawing.Size(1242, 639);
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
            this.groupAdd.Controls.Add(this.cmbCategory);
            this.groupAdd.Controls.Add(this.lblCategory);
            this.groupAdd.Controls.Add(this.btnCancelEdit);
            this.groupAdd.Font = new System.Drawing.Font("Century Gothic", 15F);
            this.groupAdd.Location = new System.Drawing.Point(97, 41);
            this.groupAdd.Margin = new System.Windows.Forms.Padding(2);
            this.groupAdd.Name = "groupAdd";
            this.groupAdd.Padding = new System.Windows.Forms.Padding(2);
            this.groupAdd.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupAdd.Size = new System.Drawing.Size(1016, 516);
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
            this.btnClearAdd.Location = new System.Drawing.Point(179, 420);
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
            this.btnAdd.Location = new System.Drawing.Point(314, 420);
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
            this.txtNotes.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.txtNotes.Location = new System.Drawing.Point(165, 279);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(2);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(501, 106);
            this.txtNotes.TabIndex = 7;
            // 
            // dtAddDate
            // 
            this.dtAddDate.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.dtAddDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtAddDate.Location = new System.Drawing.Point(165, 232);
            this.dtAddDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtAddDate.Name = "dtAddDate";
            this.dtAddDate.Size = new System.Drawing.Size(501, 32);
            this.dtAddDate.TabIndex = 5;
            // 
            // txtPrice
            // 
            this.txtPrice.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.txtPrice.Location = new System.Drawing.Point(165, 139);
            this.txtPrice.Margin = new System.Windows.Forms.Padding(2);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(501, 32);
            this.txtPrice.TabIndex = 3;
            this.txtPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPrice_KeyPress);
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.txtName.Location = new System.Drawing.Point(165, 90);
            this.txtName.Margin = new System.Windows.Forms.Padding(2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(501, 32);
            this.txtName.TabIndex = 1;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotes.Location = new System.Drawing.Point(731, 281);
            this.lblNotes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(156, 25);
            this.lblNotes.TabIndex = 6;
            this.lblNotes.Text = "ملاحظات (اختياري):";
            // 
            // lblAddDate
            // 
            this.lblAddDate.AutoSize = true;
            this.lblAddDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddDate.Location = new System.Drawing.Point(731, 232);
            this.lblAddDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddDate.Name = "lblAddDate";
            this.lblAddDate.Size = new System.Drawing.Size(64, 25);
            this.lblAddDate.TabIndex = 4;
            this.lblAddDate.Text = "التاريخ:";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.Location = new System.Drawing.Point(731, 146);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(100, 25);
            this.lblPrice.TabIndex = 2;
            this.lblPrice.Text = "المبلغ (ج.م):";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(731, 92);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(121, 25);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "اسم المصروف:";
            // 
            // cmbCategory
            // 
            this.cmbCategory.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.cmbCategory.Items.AddRange(new object[] {
            "عام",
            "إيجار",
            "كهرباء وماء",
            "رواتب ومكافآت",
            "صيانة",
            "تسويق",
            "نقل ومواصلات",
            "مشتريات",
            "أخرى"});
            this.cmbCategory.Location = new System.Drawing.Point(165, 186);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(501, 31);
            this.cmbCategory.TabIndex = 10;
            this.cmbCategory.Text = "عام";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.74545F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.Location = new System.Drawing.Point(731, 192);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(47, 25);
            this.lblCategory.TabIndex = 11;
            this.lblCategory.Text = "الفئة:";
            // 
            // btnCancelEdit
            // 
            this.btnCancelEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.btnCancelEdit.FlatAppearance.BorderSize = 0;
            this.btnCancelEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelEdit.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold);
            this.btnCancelEdit.ForeColor = System.Drawing.Color.White;
            this.btnCancelEdit.Location = new System.Drawing.Point(44, 420);
            this.btnCancelEdit.Name = "btnCancelEdit";
            this.btnCancelEdit.Size = new System.Drawing.Size(120, 37);
            this.btnCancelEdit.TabIndex = 12;
            this.btnCancelEdit.Text = "إلغاء التعديل";
            this.btnCancelEdit.UseVisualStyleBackColor = false;
            this.btnCancelEdit.Visible = false;
            this.btnCancelEdit.Click += new System.EventHandler(this.btnCancelEdit_Click);
            // 
            // tabSearch
            // 
            this.tabSearch.BackColor = System.Drawing.Color.White;
            this.tabSearch.Controls.Add(this.dgvSearch);
            this.tabSearch.Controls.Add(this.panelSearch);
            this.tabSearch.Location = new System.Drawing.Point(4, 32);
            this.tabSearch.Margin = new System.Windows.Forms.Padding(2);
            this.tabSearch.Name = "tabSearch";
            this.tabSearch.Padding = new System.Windows.Forms.Padding(2);
            this.tabSearch.Size = new System.Drawing.Size(1242, 639);
            this.tabSearch.TabIndex = 1;
            this.tabSearch.Text = "بحث";
            // 
            // dgvSearch
            // 
            this.dgvSearch.AllowUserToAddRows = false;
            this.dgvSearch.AllowUserToDeleteRows = false;
            this.dgvSearch.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Century Gothic", 13F);
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSearch.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.dgvSearch.ColumnHeadersHeight = 38;
            this.dgvSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSearch.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSearchNo,
            this.colSearchId,
            this.colSearchName,
            this.colSearchCategory,
            this.colSearchPrice,
            this.colSearchDate,
            this.colSearchNotes,
            this.colSearchAddedBy,
            this.colSearchEdit,
            this.colSearchDelete});
            this.dgvSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSearch.EnableHeadersVisualStyles = false;
            this.dgvSearch.Location = new System.Drawing.Point(2, 84);
            this.dgvSearch.Margin = new System.Windows.Forms.Padding(2);
            this.dgvSearch.Name = "dgvSearch";
            this.dgvSearch.ReadOnly = true;
            this.dgvSearch.RowHeadersVisible = false;
            this.dgvSearch.RowHeadersWidth = 45;
            this.dgvSearch.RowTemplate.Height = 36;
            this.dgvSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSearch.Size = new System.Drawing.Size(1238, 553);
            this.dgvSearch.TabIndex = 1;
            this.dgvSearch.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvExpenses_CellContentClick);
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
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSearchName.DefaultCellStyle = dataGridViewCellStyle14;
            this.colSearchName.HeaderText = "الاسم";
            this.colSearchName.MinimumWidth = 6;
            this.colSearchName.Name = "colSearchName";
            this.colSearchName.ReadOnly = true;
            // 
            // colSearchCategory
            // 
            this.colSearchCategory.HeaderText = "الفئة";
            this.colSearchCategory.MinimumWidth = 6;
            this.colSearchCategory.Name = "colSearchCategory";
            this.colSearchCategory.ReadOnly = true;
            this.colSearchCategory.Width = 130;
            // 
            // colSearchPrice
            // 
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSearchPrice.DefaultCellStyle = dataGridViewCellStyle15;
            this.colSearchPrice.HeaderText = "المبلغ";
            this.colSearchPrice.MinimumWidth = 6;
            this.colSearchPrice.Name = "colSearchPrice";
            this.colSearchPrice.ReadOnly = true;
            this.colSearchPrice.Width = 120;
            // 
            // colSearchDate
            // 
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSearchDate.DefaultCellStyle = dataGridViewCellStyle16;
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
            this.colSearchAddedBy.Width = 140;
            // 
            // colSearchEdit
            // 
            this.colSearchEdit.HeaderText = "تعديل";
            this.colSearchEdit.MinimumWidth = 70;
            this.colSearchEdit.Name = "colSearchEdit";
            this.colSearchEdit.ReadOnly = true;
            this.colSearchEdit.Text = "تعديل";
            this.colSearchEdit.ToolTipText = "تعديل المصروف";
            this.colSearchEdit.UseColumnTextForButtonValue = true;
            this.colSearchEdit.Width = 80;
            // 
            // colSearchDelete
            // 
            this.colSearchDelete.HeaderText = "حذف";
            this.colSearchDelete.MinimumWidth = 70;
            this.colSearchDelete.Name = "colSearchDelete";
            this.colSearchDelete.ReadOnly = true;
            this.colSearchDelete.Text = "حذف";
            this.colSearchDelete.ToolTipText = "حذف المصروف";
            this.colSearchDelete.UseColumnTextForButtonValue = true;
            this.colSearchDelete.Width = 80;
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.lblSearchCount);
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
            this.panelSearch.Size = new System.Drawing.Size(1238, 82);
            this.panelSearch.TabIndex = 0;
            // 
            // lblSearchCount
            // 
            this.lblSearchCount.AutoSize = true;
            this.lblSearchCount.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold);
            this.lblSearchCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblSearchCount.Location = new System.Drawing.Point(440, 31);
            this.lblSearchCount.Name = "lblSearchCount";
            this.lblSearchCount.Size = new System.Drawing.Size(50, 19);
            this.lblSearchCount.TabIndex = 6;
            this.lblSearchCount.Text = "عدد: 0";
            // 
            // lblSearchTotalCaption
            // 
            this.lblSearchTotalCaption.AutoSize = true;
            this.lblSearchTotalCaption.Font = new System.Drawing.Font("Century Gothic", 13F, System.Drawing.FontStyle.Bold);
            this.lblSearchTotalCaption.Location = new System.Drawing.Point(52, 13);
            this.lblSearchTotalCaption.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchTotalCaption.Name = "lblSearchTotalCaption";
            this.lblSearchTotalCaption.Size = new System.Drawing.Size(64, 23);
            this.lblSearchTotalCaption.TabIndex = 5;
            this.lblSearchTotalCaption.Text = "الإجمالي";
            // 
            // lblSearchTotal
            // 
            this.lblSearchTotal.AutoSize = true;
            this.lblSearchTotal.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold);
            this.lblSearchTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblSearchTotal.Location = new System.Drawing.Point(62, 38);
            this.lblSearchTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchTotal.Name = "lblSearchTotal";
            this.lblSearchTotal.Size = new System.Drawing.Size(117, 34);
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
            this.btnExportSearch.Location = new System.Drawing.Point(586, 18);
            this.btnExportSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnExportSearch.Name = "btnExportSearch";
            this.btnExportSearch.Size = new System.Drawing.Size(56, 48);
            this.btnExportSearch.TabIndex = 4;
            this.toolTipExpenses.SetToolTip(this.btnExportSearch, "تصدير إلى Excel");
            this.btnExportSearch.UseVisualStyleBackColor = false;
            this.btnExportSearch.Click += new System.EventHandler(this.btnExportSearch_Click);
            // 
            // btnShowAll
            // 
            this.btnShowAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.btnShowAll.FlatAppearance.BorderSize = 0;
            this.btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAll.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.btnShowAll.ForeColor = System.Drawing.Color.White;
            this.btnShowAll.Location = new System.Drawing.Point(660, 18);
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
            this.btnSearch.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(804, 18);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(131, 42);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "عرض اليوم";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dtSearchDate
            // 
            this.dtSearchDate.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.dtSearchDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtSearchDate.Location = new System.Drawing.Point(967, 23);
            this.dtSearchDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtSearchDate.Name = "dtSearchDate";
            this.dtSearchDate.Size = new System.Drawing.Size(151, 32);
            this.dtSearchDate.TabIndex = 1;
            // 
            // lblSearchDate
            // 
            this.lblSearchDate.AutoSize = true;
            this.lblSearchDate.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.lblSearchDate.Location = new System.Drawing.Point(1132, 26);
            this.lblSearchDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchDate.Name = "lblSearchDate";
            this.lblSearchDate.Size = new System.Drawing.Size(52, 23);
            this.lblSearchDate.TabIndex = 0;
            this.lblSearchDate.Text = "التاريخ:";
            // 
            // tabSum
            // 
            this.tabSum.BackColor = System.Drawing.Color.White;
            this.tabSum.Controls.Add(this.dgvSum);
            this.tabSum.Controls.Add(this.panelSum);
            this.tabSum.Location = new System.Drawing.Point(4, 32);
            this.tabSum.Margin = new System.Windows.Forms.Padding(2);
            this.tabSum.Name = "tabSum";
            this.tabSum.Size = new System.Drawing.Size(1242, 639);
            this.tabSum.TabIndex = 2;
            this.tabSum.Text = "حسب المدة";
            // 
            // dgvSum
            // 
            this.dgvSum.AllowUserToAddRows = false;
            this.dgvSum.AllowUserToDeleteRows = false;
            this.dgvSum.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Century Gothic", 13F);
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSum.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            this.dgvSum.ColumnHeadersHeight = 38;
            this.dgvSum.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSum.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSumNo,
            this.colSumId,
            this.colSumName,
            this.colSumCategory,
            this.colSumPrice,
            this.colSumDate,
            this.colSumNotes,
            this.colSumAddedBy,
            this.colSumEdit,
            this.colSumDelete});
            this.dgvSum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSum.EnableHeadersVisualStyles = false;
            this.dgvSum.Location = new System.Drawing.Point(0, 81);
            this.dgvSum.Margin = new System.Windows.Forms.Padding(2);
            this.dgvSum.Name = "dgvSum";
            this.dgvSum.ReadOnly = true;
            this.dgvSum.RowHeadersVisible = false;
            this.dgvSum.RowHeadersWidth = 45;
            this.dgvSum.RowTemplate.Height = 36;
            this.dgvSum.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSum.Size = new System.Drawing.Size(1242, 558);
            this.dgvSum.TabIndex = 1;
            this.dgvSum.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvExpenses_CellContentClick);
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
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSumName.DefaultCellStyle = dataGridViewCellStyle18;
            this.colSumName.HeaderText = "الاسم";
            this.colSumName.MinimumWidth = 6;
            this.colSumName.Name = "colSumName";
            this.colSumName.ReadOnly = true;
            // 
            // colSumCategory
            // 
            this.colSumCategory.HeaderText = "الفئة";
            this.colSumCategory.MinimumWidth = 6;
            this.colSumCategory.Name = "colSumCategory";
            this.colSumCategory.ReadOnly = true;
            this.colSumCategory.Width = 130;
            // 
            // colSumPrice
            // 
            this.colSumPrice.HeaderText = "المبلغ";
            this.colSumPrice.MinimumWidth = 6;
            this.colSumPrice.Name = "colSumPrice";
            this.colSumPrice.ReadOnly = true;
            this.colSumPrice.Width = 120;
            // 
            // colSumDate
            // 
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
            this.colSumAddedBy.Width = 120;
            // 
            // colSumEdit
            // 
            this.colSumEdit.HeaderText = "تعديل";
            this.colSumEdit.MinimumWidth = 70;
            this.colSumEdit.Name = "colSumEdit";
            this.colSumEdit.ReadOnly = true;
            this.colSumEdit.Text = "تعديل";
            this.colSumEdit.ToolTipText = "تعديل المصروف";
            this.colSumEdit.UseColumnTextForButtonValue = true;
            this.colSumEdit.Width = 80;
            // 
            // colSumDelete
            // 
            this.colSumDelete.HeaderText = "حذف";
            this.colSumDelete.MinimumWidth = 70;
            this.colSumDelete.Name = "colSumDelete";
            this.colSumDelete.ReadOnly = true;
            this.colSumDelete.Text = "حذف";
            this.colSumDelete.ToolTipText = "حذف المصروف";
            this.colSumDelete.UseColumnTextForButtonValue = true;
            this.colSumDelete.Width = 80;
            // 
            // panelSum
            // 
            this.panelSum.Controls.Add(this.lblSumCount);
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
            this.panelSum.Size = new System.Drawing.Size(1242, 81);
            this.panelSum.TabIndex = 0;
            // 
            // lblSumCount
            // 
            this.lblSumCount.AutoSize = true;
            this.lblSumCount.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold);
            this.lblSumCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblSumCount.Location = new System.Drawing.Point(300, 29);
            this.lblSumCount.Name = "lblSumCount";
            this.lblSumCount.Size = new System.Drawing.Size(50, 19);
            this.lblSumCount.TabIndex = 8;
            this.lblSumCount.Text = "عدد: 0";
            // 
            // lblSumTotalCaption
            // 
            this.lblSumTotalCaption.AutoSize = true;
            this.lblSumTotalCaption.Font = new System.Drawing.Font("Century Gothic", 13F, System.Drawing.FontStyle.Bold);
            this.lblSumTotalCaption.Location = new System.Drawing.Point(76, 10);
            this.lblSumTotalCaption.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSumTotalCaption.Name = "lblSumTotalCaption";
            this.lblSumTotalCaption.Size = new System.Drawing.Size(64, 23);
            this.lblSumTotalCaption.TabIndex = 7;
            this.lblSumTotalCaption.Text = "الإجمالي";
            // 
            // lblSumTotal
            // 
            this.lblSumTotal.AutoSize = true;
            this.lblSumTotal.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold);
            this.lblSumTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblSumTotal.Location = new System.Drawing.Point(48, 37);
            this.lblSumTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSumTotal.Name = "lblSumTotal";
            this.lblSumTotal.Size = new System.Drawing.Size(117, 34);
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
            this.btnExportSum.Location = new System.Drawing.Point(500, 10);
            this.btnExportSum.Margin = new System.Windows.Forms.Padding(2);
            this.btnExportSum.Name = "btnExportSum";
            this.btnExportSum.Size = new System.Drawing.Size(56, 48);
            this.btnExportSum.TabIndex = 5;
            this.toolTipExpenses.SetToolTip(this.btnExportSum, "تصدير إلى Excel");
            this.btnExportSum.UseVisualStyleBackColor = false;
            this.btnExportSum.Click += new System.EventHandler(this.btnExportSum_Click);
            // 
            // btnSumSearch
            // 
            this.btnSumSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.btnSumSearch.FlatAppearance.BorderSize = 0;
            this.btnSumSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSumSearch.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.btnSumSearch.ForeColor = System.Drawing.Color.White;
            this.btnSumSearch.Location = new System.Drawing.Point(584, 21);
            this.btnSumSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSumSearch.Name = "btnSumSearch";
            this.btnSumSearch.Size = new System.Drawing.Size(116, 34);
            this.btnSumSearch.TabIndex = 4;
            this.btnSumSearch.Text = "بحث";
            this.btnSumSearch.UseVisualStyleBackColor = false;
            this.btnSumSearch.Click += new System.EventHandler(this.btnSumSearch_Click);
            // 
            // dtTo
            // 
            this.dtTo.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.Location = new System.Drawing.Point(730, 24);
            this.dtTo.Margin = new System.Windows.Forms.Padding(2);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(132, 30);
            this.dtTo.TabIndex = 3;
            // 
            // dtFrom
            // 
            this.dtFrom.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFrom.Location = new System.Drawing.Point(926, 24);
            this.dtFrom.Margin = new System.Windows.Forms.Padding(2);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(132, 30);
            this.dtFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.lblTo.Location = new System.Drawing.Point(886, 26);
            this.lblTo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(28, 23);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "إلى";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.lblFrom.Location = new System.Drawing.Point(1071, 26);
            this.lblFrom.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(26, 23);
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
            this.panelTop.Size = new System.Drawing.Size(1250, 45);
            this.panelTop.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Maroon;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Century Gothic", 12F);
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
            this.lblTitle.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1250, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "المصروفات";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Expenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 720);
            this.Controls.Add(this.tabExpenses);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Expenses";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "المصروفات | Esc إغلاق";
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
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Button btnCancelEdit;
        private System.Windows.Forms.DataGridView dgvSearch;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Label lblSearchCount;
        private System.Windows.Forms.Label lblSearchTotalCaption;
        private System.Windows.Forms.Label lblSearchTotal;
        private System.Windows.Forms.Button btnExportSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DateTimePicker dtSearchDate;
        private System.Windows.Forms.Label lblSearchDate;
        private System.Windows.Forms.DataGridView dgvSum;
        private System.Windows.Forms.Panel panelSum;
        private System.Windows.Forms.Label lblSumCount;
        private System.Windows.Forms.Label lblSumTotalCaption;
        private System.Windows.Forms.Label lblSumTotal;
        private System.Windows.Forms.ToolTip toolTipExpenses;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colSumCategory;
        private System.Windows.Forms.DataGridViewButtonColumn colSumEdit;
        private System.Windows.Forms.DataGridViewButtonColumn colSumDelete;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchNotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchAddedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSearchCategory;
        private System.Windows.Forms.DataGridViewButtonColumn colSearchEdit;
        private System.Windows.Forms.DataGridViewButtonColumn colSearchDelete;
    }
}
