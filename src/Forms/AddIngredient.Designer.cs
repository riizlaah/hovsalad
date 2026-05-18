namespace HovSalad2.Forms
{
    partial class AddIngredient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddIngredient));
            button1 = new Button();
            label1 = new Label();
            categories = new ComboBox();
            quantity = new NumericUpDown();
            ingredients = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)quantity).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(142, 235);
            button1.Name = "button1";
            button1.Size = new Size(131, 34);
            button1.TabIndex = 0;
            button1.Text = "Submit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += onSubmit;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 67);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 1;
            label1.Text = "Category";
            // 
            // categories
            // 
            categories.DropDownStyle = ComboBoxStyle.DropDownList;
            categories.FormattingEnabled = true;
            categories.Location = new Point(175, 64);
            categories.Name = "categories";
            categories.Size = new Size(206, 28);
            categories.TabIndex = 2;
            categories.SelectedIndexChanged += onCategoryChanged;
            // 
            // quantity
            // 
            quantity.Location = new Point(175, 169);
            quantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            quantity.Name = "quantity";
            quantity.Size = new Size(206, 27);
            quantity.TabIndex = 3;
            quantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // ingredients
            // 
            ingredients.DropDownStyle = ComboBoxStyle.DropDownList;
            ingredients.FormattingEnabled = true;
            ingredients.Location = new Point(175, 112);
            ingredients.Name = "ingredients";
            ingredients.Size = new Size(206, 28);
            ingredients.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 115);
            label2.Name = "label2";
            label2.Size = new Size(121, 20);
            label2.TabIndex = 4;
            label2.Text = "Ingredient Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 171);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 6;
            label3.Text = "Quantity";
            // 
            // AddIngredient
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(421, 321);
            Controls.Add(label3);
            Controls.Add(ingredients);
            Controls.Add(label2);
            Controls.Add(quantity);
            Controls.Add(categories);
            Controls.Add(label1);
            Controls.Add(button1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AddIngredient";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HovSalad - Add Ingredient Form";
            ((System.ComponentModel.ISupportInitialize)quantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private ComboBox categories;
        private NumericUpDown quantity;
        private ComboBox ingredients;
        private Label label2;
        private Label label3;
    }
}