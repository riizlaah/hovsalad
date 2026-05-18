namespace HovSalad2.Forms
{
    partial class Order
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Order));
            groupBox1 = new GroupBox();
            addSaladBtn = new Button();
            addProteinBowlBtn = new Button();
            customerName = new TextBox();
            groupBox2 = new GroupBox();
            addIngredientBtn = new Button();
            totalPriceLb = new Label();
            orderItemsTable = new DataGridView();
            groupBox3 = new GroupBox();
            ingredientsTable = new DataGridView();
            submitBtn = new Button();
            orderCodeLb = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)orderItemsTable).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ingredientsTable).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(addSaladBtn);
            groupBox1.Controls.Add(addProteinBowlBtn);
            groupBox1.Controls.Add(customerName);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(717, 75);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Customer Name";
            // 
            // addSaladBtn
            // 
            addSaladBtn.Location = new Point(385, 26);
            addSaladBtn.Name = "addSaladBtn";
            addSaladBtn.Size = new Size(150, 29);
            addSaladBtn.TabIndex = 2;
            addSaladBtn.Text = "Add Salad";
            addSaladBtn.UseVisualStyleBackColor = true;
            addSaladBtn.Click += onAddSalad;
            // 
            // addProteinBowlBtn
            // 
            addProteinBowlBtn.Location = new Point(553, 26);
            addProteinBowlBtn.Name = "addProteinBowlBtn";
            addProteinBowlBtn.Size = new Size(150, 29);
            addProteinBowlBtn.TabIndex = 1;
            addProteinBowlBtn.Text = "Add Protein Bowl";
            addProteinBowlBtn.UseVisualStyleBackColor = true;
            addProteinBowlBtn.Click += onAddProteinBowl;
            // 
            // customerName
            // 
            customerName.Location = new Point(6, 26);
            customerName.Name = "customerName";
            customerName.Size = new Size(260, 27);
            customerName.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(addIngredientBtn);
            groupBox2.Controls.Add(totalPriceLb);
            groupBox2.Controls.Add(orderItemsTable);
            groupBox2.Location = new Point(12, 110);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(717, 227);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Order Items";
            // 
            // addIngredientBtn
            // 
            addIngredientBtn.Location = new Point(553, 186);
            addIngredientBtn.Name = "addIngredientBtn";
            addIngredientBtn.Size = new Size(150, 29);
            addIngredientBtn.TabIndex = 2;
            addIngredientBtn.Text = "Add Ingredients";
            addIngredientBtn.UseVisualStyleBackColor = true;
            addIngredientBtn.Click += onAddIngredients;
            // 
            // totalPriceLb
            // 
            totalPriceLb.AutoSize = true;
            totalPriceLb.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totalPriceLb.ForeColor = SystemColors.HotTrack;
            totalPriceLb.Location = new Point(13, 186);
            totalPriceLb.Name = "totalPriceLb";
            totalPriceLb.Size = new Size(97, 25);
            totalPriceLb.TabIndex = 1;
            totalPriceLb.Text = "Total: Rp0";
            // 
            // orderItemsTable
            // 
            orderItemsTable.AllowUserToAddRows = false;
            orderItemsTable.AllowUserToDeleteRows = false;
            orderItemsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            orderItemsTable.Location = new Point(13, 29);
            orderItemsTable.Name = "orderItemsTable";
            orderItemsTable.RowHeadersVisible = false;
            orderItemsTable.RowHeadersWidth = 51;
            orderItemsTable.SelectionMode = DataGridViewSelectionMode.CellSelect;
            orderItemsTable.Size = new Size(690, 139);
            orderItemsTable.TabIndex = 0;
            orderItemsTable.DataSourceChanged += onOrderItemsDSChanged;
            orderItemsTable.CellClick += onOrderItemsCellClicked;
            orderItemsTable.CellFormatting += onOrderItemsCellFormatting;
            orderItemsTable.CellValidating += onOrderItemsCellValidating;
            orderItemsTable.CellValueChanged += onOrderItemCellValueChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(ingredientsTable);
            groupBox3.Location = new Point(12, 343);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(718, 185);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ingredients";
            // 
            // ingredientsTable
            // 
            ingredientsTable.AllowUserToAddRows = false;
            ingredientsTable.AllowUserToDeleteRows = false;
            ingredientsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ingredientsTable.Location = new Point(14, 29);
            ingredientsTable.Name = "ingredientsTable";
            ingredientsTable.RowHeadersVisible = false;
            ingredientsTable.RowHeadersWidth = 51;
            ingredientsTable.SelectionMode = DataGridViewSelectionMode.CellSelect;
            ingredientsTable.Size = new Size(690, 139);
            ingredientsTable.TabIndex = 1;
            ingredientsTable.DataSourceChanged += onIngredientsDSChanged;
            ingredientsTable.CellClick += onIngredientsCellClicked;
            ingredientsTable.CellValidating += onIngredientCellValidating;
            ingredientsTable.CellValueChanged += onIngredientCellValueChanged;
            // 
            // submitBtn
            // 
            submitBtn.Location = new Point(575, 545);
            submitBtn.Name = "submitBtn";
            submitBtn.Size = new Size(154, 38);
            submitBtn.TabIndex = 3;
            submitBtn.Text = "Submit";
            submitBtn.UseVisualStyleBackColor = true;
            submitBtn.Click += onSubmit;
            // 
            // orderCodeLb
            // 
            orderCodeLb.AutoSize = true;
            orderCodeLb.Font = new Font("Consolas", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            orderCodeLb.Location = new Point(18, 550);
            orderCodeLb.Name = "orderCodeLb";
            orderCodeLb.Size = new Size(130, 22);
            orderCodeLb.TabIndex = 4;
            orderCodeLb.Text = "Order Code: ";
            // 
            // Order
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(745, 595);
            Controls.Add(orderCodeLb);
            Controls.Add(submitBtn);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Order";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HovSalad - Order Form";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)orderItemsTable).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ingredientsTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button addSaladBtn;
        private Button addProteinBowlBtn;
        private TextBox customerName;
        private GroupBox groupBox2;
        private DataGridView orderItemsTable;
        private GroupBox groupBox3;
        private Button submitBtn;
        private Button addIngredientBtn;
        private Label totalPriceLb;
        private DataGridView ingredientsTable;
        private Label orderCodeLb;
    }
}