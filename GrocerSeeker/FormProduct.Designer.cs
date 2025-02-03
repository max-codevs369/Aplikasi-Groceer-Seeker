namespace GrocerSeeker
{
    partial class FormProduct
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
            this.label1 = new System.Windows.Forms.Label();
            this.gbList = new System.Windows.Forms.GroupBox();
            this.dgProduct = new System.Windows.Forms.DataGridView();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnEditItem = new System.Windows.Forms.Button();
            this.btnDeleteItem = new System.Windows.Forms.Button();
            this.MessageProduct = new System.Windows.Forms.Label();
            this.gbDetailProduct = new System.Windows.Forms.GroupBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.nuStock = new System.Windows.Forms.NumericUpDown();
            this.nuPrice = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.rbMeasurable = new System.Windows.Forms.RadioButton();
            this.rbCountable = new System.Windows.Forms.RadioButton();
            this.cbCategories = new System.Windows.Forms.ComboBox();
            this.txtNameProduct = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbTrasactionDetail = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBuy = new System.Windows.Forms.Button();
            this.lblDelivery = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.nuQty = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.gbList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProduct)).BeginInit();
            this.gbDetailProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuPrice)).BeginInit();
            this.gbTrasactionDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuQty)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(416, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "Product Area";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // gbList
            // 
            this.gbList.Controls.Add(this.dgProduct);
            this.gbList.Location = new System.Drawing.Point(21, 52);
            this.gbList.Name = "gbList";
            this.gbList.Size = new System.Drawing.Size(907, 256);
            this.gbList.TabIndex = 4;
            this.gbList.TabStop = false;
            this.gbList.Text = "List";
            // 
            // dgProduct
            // 
            this.dgProduct.BackgroundColor = System.Drawing.Color.White;
            this.dgProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgProduct.Location = new System.Drawing.Point(6, 19);
            this.dgProduct.Name = "dgProduct";
            this.dgProduct.ReadOnly = true;
            this.dgProduct.Size = new System.Drawing.Size(895, 222);
            this.dgProduct.TabIndex = 0;
            this.dgProduct.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProduct_CellClick);
            this.dgProduct.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProduct_CellContentClick);
            this.dgProduct.SelectionChanged += new System.EventHandler(this.dgProduct_SelectionChanged);
            // 
            // btnAddItem
            // 
            this.btnAddItem.Location = new System.Drawing.Point(365, 314);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(75, 23);
            this.btnAddItem.TabIndex = 5;
            this.btnAddItem.Text = "Add Item";
            this.btnAddItem.UseVisualStyleBackColor = true;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnEditItem
            // 
            this.btnEditItem.Location = new System.Drawing.Point(446, 314);
            this.btnEditItem.Name = "btnEditItem";
            this.btnEditItem.Size = new System.Drawing.Size(75, 23);
            this.btnEditItem.TabIndex = 6;
            this.btnEditItem.Text = "Edit Item";
            this.btnEditItem.UseVisualStyleBackColor = true;
            this.btnEditItem.Click += new System.EventHandler(this.btnEditItem_Click);
            // 
            // btnDeleteItem
            // 
            this.btnDeleteItem.Location = new System.Drawing.Point(527, 314);
            this.btnDeleteItem.Name = "btnDeleteItem";
            this.btnDeleteItem.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteItem.TabIndex = 7;
            this.btnDeleteItem.Text = "Delete Item";
            this.btnDeleteItem.UseVisualStyleBackColor = true;
            this.btnDeleteItem.Click += new System.EventHandler(this.btnDeleteItem_Click);
            // 
            // MessageProduct
            // 
            this.MessageProduct.AutoSize = true;
            this.MessageProduct.ForeColor = System.Drawing.Color.Red;
            this.MessageProduct.Location = new System.Drawing.Point(465, 340);
            this.MessageProduct.Name = "MessageProduct";
            this.MessageProduct.Size = new System.Drawing.Size(50, 13);
            this.MessageProduct.TabIndex = 8;
            this.MessageProduct.Text = "Message";
            // 
            // gbDetailProduct
            // 
            this.gbDetailProduct.Controls.Add(this.btnCancel);
            this.gbDetailProduct.Controls.Add(this.btnSave);
            this.gbDetailProduct.Controls.Add(this.nuStock);
            this.gbDetailProduct.Controls.Add(this.nuPrice);
            this.gbDetailProduct.Controls.Add(this.label7);
            this.gbDetailProduct.Controls.Add(this.label6);
            this.gbDetailProduct.Controls.Add(this.cbStatus);
            this.gbDetailProduct.Controls.Add(this.rbMeasurable);
            this.gbDetailProduct.Controls.Add(this.rbCountable);
            this.gbDetailProduct.Controls.Add(this.cbCategories);
            this.gbDetailProduct.Controls.Add(this.txtNameProduct);
            this.gbDetailProduct.Controls.Add(this.label5);
            this.gbDetailProduct.Controls.Add(this.label4);
            this.gbDetailProduct.Controls.Add(this.label3);
            this.gbDetailProduct.Controls.Add(this.label2);
            this.gbDetailProduct.Location = new System.Drawing.Point(21, 363);
            this.gbDetailProduct.Name = "gbDetailProduct";
            this.gbDetailProduct.Size = new System.Drawing.Size(461, 169);
            this.gbDetailProduct.TabIndex = 9;
            this.gbDetailProduct.TabStop = false;
            this.gbDetailProduct.Text = "Details";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(345, 120);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(264, 120);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // nuStock
            // 
            this.nuStock.DecimalPlaces = 2;
            this.nuStock.Location = new System.Drawing.Point(322, 57);
            this.nuStock.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nuStock.Name = "nuStock";
            this.nuStock.Size = new System.Drawing.Size(52, 20);
            this.nuStock.TabIndex = 12;
            // 
            // nuPrice
            // 
            this.nuPrice.DecimalPlaces = 2;
            this.nuPrice.Location = new System.Drawing.Point(322, 25);
            this.nuPrice.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nuPrice.Name = "nuPrice";
            this.nuPrice.Size = new System.Drawing.Size(52, 20);
            this.nuPrice.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(261, 60);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(57, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Unit Stock";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(261, 27);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Price/Unit";
            // 
            // cbStatus
            // 
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Location = new System.Drawing.Point(77, 122);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(145, 21);
            this.cbStatus.TabIndex = 8;
            // 
            // rbMeasurable
            // 
            this.rbMeasurable.AutoSize = true;
            this.rbMeasurable.Location = new System.Drawing.Point(182, 91);
            this.rbMeasurable.Name = "rbMeasurable";
            this.rbMeasurable.Size = new System.Drawing.Size(114, 17);
            this.rbMeasurable.TabIndex = 7;
            this.rbMeasurable.TabStop = true;
            this.rbMeasurable.Text = "Measurable (kg/ltr)";
            this.rbMeasurable.UseVisualStyleBackColor = true;
            // 
            // rbCountable
            // 
            this.rbCountable.AutoSize = true;
            this.rbCountable.Location = new System.Drawing.Point(77, 91);
            this.rbCountable.Name = "rbCountable";
            this.rbCountable.Size = new System.Drawing.Size(99, 17);
            this.rbCountable.TabIndex = 6;
            this.rbCountable.TabStop = true;
            this.rbCountable.Text = "Countable (pcs)";
            this.rbCountable.UseVisualStyleBackColor = true;
            // 
            // cbCategories
            // 
            this.cbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategories.FormattingEnabled = true;
            this.cbCategories.Location = new System.Drawing.Point(77, 57);
            this.cbCategories.Name = "cbCategories";
            this.cbCategories.Size = new System.Drawing.Size(145, 21);
            this.cbCategories.TabIndex = 5;
            // 
            // txtNameProduct
            // 
            this.txtNameProduct.Location = new System.Drawing.Point(77, 27);
            this.txtNameProduct.Name = "txtNameProduct";
            this.txtNameProduct.Size = new System.Drawing.Size(117, 20);
            this.txtNameProduct.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 125);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "Status";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Unit Type";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Category";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Name";
            // 
            // gbTrasactionDetail
            // 
            this.gbTrasactionDetail.Controls.Add(this.btnClear);
            this.gbTrasactionDetail.Controls.Add(this.btnBuy);
            this.gbTrasactionDetail.Controls.Add(this.lblDelivery);
            this.gbTrasactionDetail.Controls.Add(this.lblTotalPrice);
            this.gbTrasactionDetail.Controls.Add(this.nuQty);
            this.gbTrasactionDetail.Controls.Add(this.label10);
            this.gbTrasactionDetail.Controls.Add(this.label9);
            this.gbTrasactionDetail.Controls.Add(this.label8);
            this.gbTrasactionDetail.Location = new System.Drawing.Point(502, 363);
            this.gbTrasactionDetail.Name = "gbTrasactionDetail";
            this.gbTrasactionDetail.Size = new System.Drawing.Size(426, 169);
            this.gbTrasactionDetail.TabIndex = 10;
            this.gbTrasactionDetail.TabStop = false;
            this.gbTrasactionDetail.Text = "Transactional Area";
            this.gbTrasactionDetail.Enter += new System.EventHandler(this.gbTrasactionDetail_Enter);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(284, 73);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(85, 31);
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnBuy
            // 
            this.btnBuy.Location = new System.Drawing.Point(284, 23);
            this.btnBuy.Name = "btnBuy";
            this.btnBuy.Size = new System.Drawing.Size(85, 31);
            this.btnBuy.TabIndex = 18;
            this.btnBuy.Text = "Buy Item";
            this.btnBuy.UseVisualStyleBackColor = true;
            this.btnBuy.Click += new System.EventHandler(this.btnBuy_Click);
            // 
            // lblDelivery
            // 
            this.lblDelivery.AutoSize = true;
            this.lblDelivery.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDelivery.Location = new System.Drawing.Point(101, 85);
            this.lblDelivery.Name = "lblDelivery";
            this.lblDelivery.Size = new System.Drawing.Size(35, 21);
            this.lblDelivery.TabIndex = 17;
            this.lblDelivery.Text = "0,0";
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPrice.Location = new System.Drawing.Point(101, 52);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(35, 21);
            this.lblTotalPrice.TabIndex = 16;
            this.lblTotalPrice.Text = "0,0";
            // 
            // nuQty
            // 
            this.nuQty.DecimalPlaces = 2;
            this.nuQty.Location = new System.Drawing.Point(105, 23);
            this.nuQty.Name = "nuQty";
            this.nuQty.Size = new System.Drawing.Size(105, 20);
            this.nuQty.TabIndex = 13;
            this.nuQty.ValueChanged += new System.EventHandler(this.nuQty_ValueChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(22, 91);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(68, 13);
            this.label10.TabIndex = 15;
            this.label10.Text = "Delivery cost";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(22, 57);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(31, 13);
            this.label9.TabIndex = 14;
            this.label9.Text = "Total";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(22, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(46, 13);
            this.label8.TabIndex = 13;
            this.label8.Text = "Quantity";
            // 
            // FormProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 544);
            this.Controls.Add(this.gbTrasactionDetail);
            this.Controls.Add(this.gbDetailProduct);
            this.Controls.Add(this.MessageProduct);
            this.Controls.Add(this.btnDeleteItem);
            this.Controls.Add(this.btnEditItem);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.gbList);
            this.Controls.Add(this.label1);
            this.Name = "FormProduct";
            this.Text = "FormProduct";
            this.Load += new System.EventHandler(this.FormProduct_Load);
            this.gbList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgProduct)).EndInit();
            this.gbDetailProduct.ResumeLayout(false);
            this.gbDetailProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuPrice)).EndInit();
            this.gbTrasactionDetail.ResumeLayout(false);
            this.gbTrasactionDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbList;
        private System.Windows.Forms.DataGridView dgProduct;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnEditItem;
        private System.Windows.Forms.Button btnDeleteItem;
        private System.Windows.Forms.Label MessageProduct;
        private System.Windows.Forms.GroupBox gbDetailProduct;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNameProduct;
        private System.Windows.Forms.RadioButton rbMeasurable;
        private System.Windows.Forms.RadioButton rbCountable;
        private System.Windows.Forms.ComboBox cbCategories;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nuStock;
        private System.Windows.Forms.NumericUpDown nuPrice;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox gbTrasactionDetail;
        private System.Windows.Forms.NumericUpDown nuQty;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblDelivery;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBuy;
    }
}