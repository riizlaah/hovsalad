namespace PC_25.Forms
{
    partial class ViewOrder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewOrder));
            this.panel1 = new System.Windows.Forms.Panel();
            this.custName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.total = new System.Windows.Forms.Label();
            this.orderItems = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ingredients = new System.Windows.Forms.DataGridView();
            this.button4 = new System.Windows.Forms.Button();
            this.orderCode = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderItems)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ingredients)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.custName);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(708, 75);
            this.panel1.TabIndex = 0;
            // 
            // custName
            // 
            this.custName.Location = new System.Drawing.Point(17, 40);
            this.custName.Name = "custName";
            this.custName.ReadOnly = true;
            this.custName.Size = new System.Drawing.Size(143, 20);
            this.custName.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Customer Name";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.total);
            this.groupBox1.Controls.Add(this.orderItems);
            this.groupBox1.Location = new System.Drawing.Point(12, 94);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(708, 223);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Order Items";
            // 
            // total
            // 
            this.total.AutoSize = true;
            this.total.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.total.ForeColor = System.Drawing.SystemColors.Highlight;
            this.total.Location = new System.Drawing.Point(13, 178);
            this.total.Name = "total";
            this.total.Size = new System.Drawing.Size(97, 20);
            this.total.TabIndex = 5;
            this.total.Text = "Total : Rp0";
            // 
            // orderItems
            // 
            this.orderItems.AllowUserToAddRows = false;
            this.orderItems.AllowUserToDeleteRows = false;
            this.orderItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.orderItems.Location = new System.Drawing.Point(13, 23);
            this.orderItems.Name = "orderItems";
            this.orderItems.Size = new System.Drawing.Size(695, 130);
            this.orderItems.TabIndex = 4;
            this.orderItems.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.onOrderItemCellClicked);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ingredients);
            this.groupBox2.Location = new System.Drawing.Point(12, 323);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(708, 161);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Ingredients";
            // 
            // ingredients
            // 
            this.ingredients.AllowUserToAddRows = false;
            this.ingredients.AllowUserToDeleteRows = false;
            this.ingredients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ingredients.Location = new System.Drawing.Point(7, 15);
            this.ingredients.Name = "ingredients";
            this.ingredients.Size = new System.Drawing.Size(695, 130);
            this.ingredients.TabIndex = 5;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(586, 496);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(128, 36);
            this.button4.TabIndex = 4;
            this.button4.Text = "Back To Home";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.onBack);
            // 
            // orderCode
            // 
            this.orderCode.AutoSize = true;
            this.orderCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderCode.Location = new System.Drawing.Point(21, 503);
            this.orderCode.Name = "orderCode";
            this.orderCode.Size = new System.Drawing.Size(126, 20);
            this.orderCode.TabIndex = 6;
            this.orderCode.Text = "Order Code : ?";
            // 
            // ViewOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(728, 544);
            this.Controls.Add(this.orderCode);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ViewOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HovSalad - Order";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderItems)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ingredients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView orderItems;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView ingredients;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox custName;
        private System.Windows.Forms.Label total;
        private System.Windows.Forms.Label orderCode;
    }
}