
namespace InventoryOrder.Forms
{
    partial class ProductModules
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductModules));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.txtFatId = new System.Windows.Forms.TextBox();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.txtsell = new System.Windows.Forms.TextBox();
            this.txtpurch = new System.Windows.Forms.TextBox();
            this.txtQTY = new System.Windows.Forms.TextBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.grpFatoraItems = new System.Windows.Forms.GroupBox();
            this.dgvFatoraItems = new System.Windows.Forms.DataGridView();
            this.colSeq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSell = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.grpFatoraItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFatoraItems)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblHint);
            this.groupBox1.Controls.Add(this.txtFatId);
            this.groupBox1.Controls.Add(this.txttotal);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.txtsell);
            this.groupBox1.Controls.Add(this.txtpurch);
            this.groupBox1.Controls.Add(this.txtQTY);
            this.groupBox1.Controls.Add(this.txtname);
            this.groupBox1.Controls.Add(this.txtID);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.30189F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(11, 11);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(620, 627);
            this.groupBox1.TabIndex = 26;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "إضافة المنتجات";
            // 
            // lblHint
            // 
            this.lblHint.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(20, 43);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(560, 28);
            this.lblHint.TabIndex = 42;
            this.lblHint.Text = "أدخل كود الصنف للبدء";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtFatId
            // 
            this.txtFatId.Enabled = false;
            this.txtFatId.Font = new System.Drawing.Font("Century Gothic", 14.26415F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFatId.Location = new System.Drawing.Point(20, 90);
            this.txtFatId.Name = "txtFatId";
            this.txtFatId.ReadOnly = true;
            this.txtFatId.Size = new System.Drawing.Size(400, 34);
            this.txtFatId.TabIndex = 41;
            this.txtFatId.TextChanged += new System.EventHandler(this.txtFatId_TextChanged);
            // 
            // txttotal
            // 
            this.txttotal.Enabled = false;
            this.txttotal.Font = new System.Drawing.Font("Century Gothic", 14.26415F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttotal.Location = new System.Drawing.Point(20, 477);
            this.txttotal.Name = "txttotal";
            this.txttotal.ReadOnly = true;
            this.txttotal.Size = new System.Drawing.Size(400, 34);
            this.txttotal.TabIndex = 40;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 16.30189F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(430, 479);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 31);
            this.label7.TabIndex = 39;
            this.label7.Text = "اجمالي:";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Maroon;
            this.button1.CausesValidation = false;
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Century Gothic", 16.30189F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.Control;
            this.button1.Location = new System.Drawing.Point(20, 541);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(190, 69);
            this.button1.TabIndex = 38;
            this.button1.Text = "الغاء";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Century Gothic", 16.30189F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.SystemColors.Control;
            this.button3.Location = new System.Drawing.Point(230, 541);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(230, 69);
            this.button3.TabIndex = 37;
            this.button3.Text = "اضافة منتج";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // txtsell
            // 
            this.txtsell.Enabled = false;
            this.txtsell.Font = new System.Drawing.Font("Century Gothic", 14.26415F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsell.Location = new System.Drawing.Point(20, 405);
            this.txtsell.Name = "txtsell";
            this.txtsell.Size = new System.Drawing.Size(400, 34);
            this.txtsell.TabIndex = 36;
            this.txtsell.TextChanged += new System.EventHandler(this.txtsell_TextChanged);
            this.txtsell.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MoveNextOnEnter);
            this.txtsell.Validated += new System.EventHandler(this.txtsell_Validated);
            // 
            // txtpurch
            // 
            this.txtpurch.Font = new System.Drawing.Font("Century Gothic", 14.26415F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpurch.Location = new System.Drawing.Point(20, 342);
            this.txtpurch.Name = "txtpurch";
            this.txtpurch.Size = new System.Drawing.Size(400, 34);
            this.txtpurch.TabIndex = 35;
            this.txtpurch.TextChanged += new System.EventHandler(this.txtpurch_TextChanged);
            this.txtpurch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MoveNextOnEnter);
            this.txtpurch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtpurch_KeyPress_1);
            this.txtpurch.Validated += new System.EventHandler(this.txtpurch_Validated);
            // 
            // txtQTY
            // 
            this.txtQTY.Font = new System.Drawing.Font("Century Gothic", 14.26415F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQTY.Location = new System.Drawing.Point(20, 279);
            this.txtQTY.Name = "txtQTY";
            this.txtQTY.Size = new System.Drawing.Size(400, 34);
            this.txtQTY.TabIndex = 34;
            this.txtQTY.TextChanged += new System.EventHandler(this.txtQTY_TextChanged);
            this.txtQTY.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MoveNextOnEnter);
            this.txtQTY.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQTY_KeyPress_1);
            // 
            // txtname
            // 
            this.txtname.Font = new System.Drawing.Font("Century Gothic", 14.26415F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtname.Location = new System.Drawing.Point(20, 217);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(400, 34);
            this.txtname.TabIndex = 33;
            this.txtname.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MoveNextOnEnter);
            // 
            // txtID
            // 
            this.txtID.Font = new System.Drawing.Font("Century Gothic", 14.26415F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.Location = new System.Drawing.Point(20, 153);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(400, 34);
            this.txtID.TabIndex = 32;
            this.txtID.TextChanged += new System.EventHandler(this.txtID_TextChanged_1);
            this.txtID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtID_KeyDown);
            this.txtID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtID_KeyPress_1);
            this.txtID.Validated += new System.EventHandler(this.txtID_Validated_1);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 16.30189F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(430, 407);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 31);
            this.label6.TabIndex = 31;
            this.label6.Text = "سعر البيع:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 16.30189F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(430, 344);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(125, 31);
            this.label5.TabIndex = 30;
            this.label5.Text = "سعر الشراء:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 16.30189F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(430, 217);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 31);
            this.label4.TabIndex = 29;
            this.label4.Text = "الوصف:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 16.30189F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(430, 281);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 31);
            this.label3.TabIndex = 28;
            this.label3.Text = "الكمية:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 16.30189F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(430, 155);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 31);
            this.label2.TabIndex = 27;
            this.label2.Text = "كود الصنف:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 16.30189F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(430, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 31);
            this.label1.TabIndex = 26;
            this.label1.Text = "كود الفاتورة:";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.grpFatoraItems);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.panel1.Size = new System.Drawing.Size(1180, 651);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // grpFatoraItems
            // 
            this.grpFatoraItems.Controls.Add(this.dgvFatoraItems);
            this.grpFatoraItems.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.grpFatoraItems.Location = new System.Drawing.Point(640, 11);
            this.grpFatoraItems.Name = "grpFatoraItems";
            this.grpFatoraItems.Size = new System.Drawing.Size(520, 627);
            this.grpFatoraItems.TabIndex = 27;
            this.grpFatoraItems.TabStop = false;
            this.grpFatoraItems.Text = "أصناف الفاتورة الحالية";
            // 
            // dgvFatoraItems
            // 
            this.dgvFatoraItems.AllowUserToAddRows = false;
            this.dgvFatoraItems.AllowUserToDeleteRows = false;
            this.dgvFatoraItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFatoraItems.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 14F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFatoraItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvFatoraItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFatoraItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSeq,
            this.colProductId,
            this.colProductName,
            this.colQty,
            this.colPurch,
            this.colSell,
            this.colTotal});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 14F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFatoraItems.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvFatoraItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFatoraItems.EnableHeadersVisualStyles = false;
            this.dgvFatoraItems.Location = new System.Drawing.Point(3, 30);
            this.dgvFatoraItems.MultiSelect = false;
            this.dgvFatoraItems.Name = "dgvFatoraItems";
            this.dgvFatoraItems.ReadOnly = true;
            this.dgvFatoraItems.RowHeadersVisible = false;
            this.dgvFatoraItems.RowHeadersWidth = 47;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            this.dgvFatoraItems.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvFatoraItems.RowTemplate.Height = 32;
            this.dgvFatoraItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFatoraItems.Size = new System.Drawing.Size(514, 594);
            this.dgvFatoraItems.TabIndex = 0;
            this.dgvFatoraItems.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFatoraItems_CellDoubleClick);
            // 
            // colSeq
            // 
            this.colSeq.FillWeight = 35F;
            this.colSeq.HeaderText = "#";
            this.colSeq.MinimumWidth = 6;
            this.colSeq.Name = "colSeq";
            this.colSeq.ReadOnly = true;
            // 
            // colProductId
            // 
            this.colProductId.FillWeight = 70F;
            this.colProductId.HeaderText = "الكود";
            this.colProductId.MinimumWidth = 6;
            this.colProductId.Name = "colProductId";
            this.colProductId.ReadOnly = true;
            // 
            // colProductName
            // 
            this.colProductName.FillWeight = 120F;
            this.colProductName.HeaderText = "الوصف";
            this.colProductName.MinimumWidth = 6;
            this.colProductName.Name = "colProductName";
            this.colProductName.ReadOnly = true;
            // 
            // colQty
            // 
            this.colQty.FillWeight = 50F;
            this.colQty.HeaderText = "الكمية";
            this.colQty.MinimumWidth = 6;
            this.colQty.Name = "colQty";
            this.colQty.ReadOnly = true;
            // 
            // colPurch
            // 
            this.colPurch.FillWeight = 60F;
            this.colPurch.HeaderText = "شراء";
            this.colPurch.MinimumWidth = 6;
            this.colPurch.Name = "colPurch";
            this.colPurch.ReadOnly = true;
            // 
            // colSell
            // 
            this.colSell.FillWeight = 60F;
            this.colSell.HeaderText = "بيع";
            this.colSell.MinimumWidth = 6;
            this.colSell.Name = "colSell";
            this.colSell.ReadOnly = true;
            // 
            // colTotal
            // 
            this.colTotal.FillWeight = 60F;
            this.colTotal.HeaderText = "اجمالي";
            this.colTotal.MinimumWidth = 6;
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // ProductModules
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 651);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductModules";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ادخال بيانات المنتج";
            this.Load += new System.EventHandler(this.ProductModules_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.grpFatoraItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFatoraItems)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblHint;
        public System.Windows.Forms.TextBox txtFatId;
        public System.Windows.Forms.TextBox txttotal;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
        public System.Windows.Forms.TextBox txtsell;
        public System.Windows.Forms.TextBox txtpurch;
        public System.Windows.Forms.TextBox txtQTY;
        public System.Windows.Forms.TextBox txtname;
        public System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox grpFatoraItems;
        private System.Windows.Forms.DataGridView dgvFatoraItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSeq;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSell;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
    }
}