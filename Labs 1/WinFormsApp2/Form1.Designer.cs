namespace WinFormsApp2
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            txtNum1 = new Label();
            txtNum2 = new Label();
            textBoxNum1 = new TextBox();
            textBoxNum2 = new TextBox();
            groupBox1 = new GroupBox();
            textBoxSum = new TextBox();
            labelSum = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Green;
            button1.ForeColor = Color.White;
            button1.Location = new Point(239, 387);
            button1.Name = "button1";
            button1.Size = new Size(296, 63);
            button1.TabIndex = 0;
            button1.Text = "Find Sum";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtNum1
            // 
            txtNum1.AutoSize = true;
            txtNum1.Font = new Font("Segoe UI Semibold", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNum1.Location = new Point(239, 68);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(154, 50);
            txtNum1.TabIndex = 1;
            txtNum1.Text = "First No";
            txtNum1.Click += txtNum1_Click;
            // 
            // txtNum2
            // 
            txtNum2.AutoSize = true;
            txtNum2.Font = new Font("Segoe UI Semibold", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNum2.Location = new Point(239, 218);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(205, 50);
            txtNum2.TabIndex = 2;
            txtNum2.Text = "Second No";
            // 
            // textBoxNum1
            // 
            textBoxNum1.Location = new Point(239, 144);
            textBoxNum1.MaxLength = 5;
            textBoxNum1.Name = "textBoxNum1";
            textBoxNum1.PlaceholderText = "Enter first no";
            textBoxNum1.Size = new Size(296, 39);
            textBoxNum1.TabIndex = 3;
            textBoxNum1.TextChanged += textBoxNum1_TextChanged;
            // 
            // textBoxNum2
            // 
            textBoxNum2.Location = new Point(239, 286);
            textBoxNum2.MaxLength = 5;
            textBoxNum2.Name = "textBoxNum2";
            textBoxNum2.PlaceholderText = "Enter Second no";
            textBoxNum2.Size = new Size(296, 39);
            textBoxNum2.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBoxSum);
            groupBox1.Controls.Add(labelSum);
            groupBox1.Controls.Add(textBoxNum2);
            groupBox1.Controls.Add(textBoxNum1);
            groupBox1.Controls.Add(txtNum2);
            groupBox1.Controls.Add(txtNum1);
            groupBox1.Controls.Add(button1);
            groupBox1.Location = new Point(39, 25);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1105, 687);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Calculator";
            // 
            // textBoxSum
            // 
            textBoxSum.Location = new Point(246, 543);
            textBoxSum.Name = "textBoxSum";
            textBoxSum.PlaceholderText = "Sum of nums";
            textBoxSum.Size = new Size(291, 39);
            textBoxSum.TabIndex = 6;
            textBoxSum.TextChanged += textBoxSum_TextChanged;
            // 
            // labelSum
            // 
            labelSum.AutoSize = true;
            labelSum.Location = new Point(246, 492);
            labelSum.Name = "labelSum";
            labelSum.Size = new Size(85, 32);
            labelSum.TabIndex = 5;
            labelSum.Text = "Sum is";
            labelSum.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1519, 737);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Calculator";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Label txtNum1;
        private Label txtNum2;
        private TextBox textBoxNum1;
        private TextBox textBoxNum2;
        private GroupBox groupBox1;
        private Label labelSum;
        private TextBox textBoxSum;
    }
}
