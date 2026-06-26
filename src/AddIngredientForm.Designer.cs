namespace HovSalad
{
    partial class AddIngredientForm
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
            label1 = new Label();
            categories = new ComboBox();
            ingredients = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            quantity = new NumericUpDown();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)quantity).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 28);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "Category";
            // 
            // categories
            // 
            categories.DropDownStyle = ComboBoxStyle.DropDownList;
            categories.FormattingEnabled = true;
            categories.Location = new Point(139, 25);
            categories.Name = "categories";
            categories.Size = new Size(160, 23);
            categories.TabIndex = 1;
            categories.SelectedIndexChanged += onCategoryChanged;
            // 
            // ingredients
            // 
            ingredients.DropDownStyle = ComboBoxStyle.DropDownList;
            ingredients.FormattingEnabled = true;
            ingredients.Location = new Point(139, 63);
            ingredients.Name = "ingredients";
            ingredients.Size = new Size(160, 23);
            ingredients.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 66);
            label2.Name = "label2";
            label2.Size = new Size(96, 15);
            label2.TabIndex = 2;
            label2.Text = "Ingredient Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 106);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 4;
            label3.Text = "Quantity";
            // 
            // quantity
            // 
            quantity.Location = new Point(139, 104);
            quantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            quantity.Name = "quantity";
            quantity.Size = new Size(160, 23);
            quantity.TabIndex = 5;
            quantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // button1
            // 
            button1.Location = new Point(103, 155);
            button1.Name = "button1";
            button1.Size = new Size(110, 23);
            button1.TabIndex = 6;
            button1.Text = "Submit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += onSubmit;
            // 
            // AddIngredientForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(325, 190);
            Controls.Add(button1);
            Controls.Add(quantity);
            Controls.Add(label3);
            Controls.Add(ingredients);
            Controls.Add(label2);
            Controls.Add(categories);
            Controls.Add(label1);
            Name = "AddIngredientForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddIngredientForm";
            ((System.ComponentModel.ISupportInitialize)quantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox categories;
        private ComboBox ingredients;
        private Label label2;
        private Label label3;
        private NumericUpDown quantity;
        private Button button1;
    }
}