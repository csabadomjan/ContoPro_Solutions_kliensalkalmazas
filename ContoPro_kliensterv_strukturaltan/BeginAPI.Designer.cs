namespace ContoPro_kliensterv_strukturaltan
{
    partial class BeginAPI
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
            label2 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(0, 0, 192);
            label1.ForeColor = Color.Cyan;
            label1.Location = new Point(191, 83);
            label1.Name = "label1";
            label1.Size = new Size(411, 32);
            label1.TabIndex = 0;
            label1.Text = "AZ ADATOK LEKÉRÉSE ELKEZDŐDÖTT";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(0, 0, 192);
            label2.ForeColor = Color.Cyan;
            label2.Location = new Point(212, 140);
            label2.Name = "label2";
            label2.Size = new Size(341, 32);
            label2.TabIndex = 1;
            label2.Text = "Hamarosan elérhetőek lesznek";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button1.DialogResult = DialogResult.OK;
            button1.Location = new Point(139, 243);
            button1.Name = "button1";
            button1.Size = new Size(494, 46);
            button1.TabIndex = 2;
            button1.Text = "Rendben, folytatom az adatok lekérését";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // BeginAPI
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "BeginAPI";
            Text = "BeginAPI";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button button1;
    }
}