namespace HovSalad
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            timeLb = new Label();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // timeLb
            // 
            timeLb.AutoSize = true;
            timeLb.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            timeLb.Location = new Point(12, 9);
            timeLb.Name = "timeLb";
            timeLb.Size = new Size(43, 21);
            timeLb.TabIndex = 0;
            timeLb.Text = "time";
            // 
            // button1
            // 
            button1.Location = new Point(212, 310);
            button1.Name = "button1";
            button1.Size = new Size(108, 35);
            button1.TabIndex = 1;
            button1.Text = "ORDER NOW";
            button1.UseVisualStyleBackColor = true;
            button1.Click += onOrder;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(115, 61);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(294, 210);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(518, 357);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(timeLb);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HovSalad";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label timeLb;
        private Button button1;
        private PictureBox pictureBox1;
    }
}
