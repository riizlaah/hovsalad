namespace HovSalad
{
    partial class OrderForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderForm));
            groupBox1 = new GroupBox();
            addSalad = new Button();
            addProteinBowl = new Button();
            customerName = new TextBox();
            groupBox2 = new GroupBox();
            priceLb = new Label();
            addIngredients = new Button();
            orderItemsTable = new DataGridView();
            groupBox3 = new GroupBox();
            ingredientTable = new DataGridView();
            submitBtn = new Button();
            orderCodeLb = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)orderItemsTable).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ingredientTable).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(addSalad);
            groupBox1.Controls.Add(addProteinBowl);
            groupBox1.Controls.Add(customerName);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 66);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Customer Name";
            // 
            // addSalad
            // 
            addSalad.Location = new Point(505, 24);
            addSalad.Name = "addSalad";
            addSalad.Size = new Size(113, 23);
            addSalad.TabIndex = 2;
            addSalad.Text = "Add Salad";
            addSalad.UseVisualStyleBackColor = true;
            addSalad.Click += onAddSalad;
            // 
            // addProteinBowl
            // 
            addProteinBowl.Location = new Point(624, 24);
            addProteinBowl.Name = "addProteinBowl";
            addProteinBowl.Size = new Size(133, 23);
            addProteinBowl.TabIndex = 1;
            addProteinBowl.Text = "Add Protein Bowl";
            addProteinBowl.UseVisualStyleBackColor = true;
            addProteinBowl.Click += onAddProtein;
            // 
            // customerName
            // 
            customerName.Location = new Point(14, 24);
            customerName.Name = "customerName";
            customerName.Size = new Size(232, 23);
            customerName.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(priceLb);
            groupBox2.Controls.Add(addIngredients);
            groupBox2.Controls.Add(orderItemsTable);
            groupBox2.Location = new Point(12, 95);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(776, 222);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Order Item";
            // 
            // priceLb
            // 
            priceLb.AutoSize = true;
            priceLb.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            priceLb.ForeColor = Color.Blue;
            priceLb.Location = new Point(14, 184);
            priceLb.Name = "priceLb";
            priceLb.Size = new Size(48, 21);
            priceLb.TabIndex = 4;
            priceLb.Text = "Price";
            // 
            // addIngredients
            // 
            addIngredients.Location = new Point(644, 185);
            addIngredients.Name = "addIngredients";
            addIngredients.Size = new Size(113, 23);
            addIngredients.TabIndex = 3;
            addIngredients.Text = "Add Ingredients";
            addIngredients.UseVisualStyleBackColor = true;
            addIngredients.Click += onAddIngredient;
            // 
            // orderItemsTable
            // 
            orderItemsTable.AllowUserToAddRows = false;
            orderItemsTable.AllowUserToDeleteRows = false;
            orderItemsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            orderItemsTable.Location = new Point(14, 22);
            orderItemsTable.Name = "orderItemsTable";
            orderItemsTable.Size = new Size(743, 148);
            orderItemsTable.TabIndex = 0;
            orderItemsTable.CellClick += onOrderItemCellClick;
            orderItemsTable.CellFormatting += onOrderItemCellFormatting;
            orderItemsTable.CellParsing += onOrderItemCellParsing;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(ingredientTable);
            groupBox3.Location = new Point(12, 323);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(776, 174);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ingredients";
            // 
            // ingredientTable
            // 
            ingredientTable.AllowUserToAddRows = false;
            ingredientTable.AllowUserToDeleteRows = false;
            ingredientTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ingredientTable.Location = new Point(14, 22);
            ingredientTable.Name = "ingredientTable";
            ingredientTable.Size = new Size(743, 148);
            ingredientTable.TabIndex = 1;
            ingredientTable.CellClick += onIngredientCellClick;
            ingredientTable.CellParsing += onIngredientCellParsing;
            // 
            // submitBtn
            // 
            submitBtn.Location = new Point(566, 515);
            submitBtn.Name = "submitBtn";
            submitBtn.Size = new Size(203, 32);
            submitBtn.TabIndex = 3;
            submitBtn.Text = "Submit";
            submitBtn.UseVisualStyleBackColor = true;
            submitBtn.Click += onSubmit;
            // 
            // orderCodeLb
            // 
            orderCodeLb.AutoSize = true;
            orderCodeLb.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            orderCodeLb.Location = new Point(26, 517);
            orderCodeLb.Name = "orderCodeLb";
            orderCodeLb.Size = new Size(48, 21);
            orderCodeLb.TabIndex = 5;
            orderCodeLb.Text = "Price";
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 559);
            Controls.Add(orderCodeLb);
            Controls.Add(submitBtn);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "OrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HovSalad - OrderForm";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)orderItemsTable).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ingredientTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button addSalad;
        private Button addProteinBowl;
        private TextBox customerName;
        private GroupBox groupBox2;
        private Label priceLb;
        private Button addIngredients;
        private DataGridView orderItemsTable;
        private GroupBox groupBox3;
        private DataGridView ingredientTable;
        private Button submitBtn;
        private Label orderCodeLb;
    }
}