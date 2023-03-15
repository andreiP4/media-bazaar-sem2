namespace DesktopAppMediaBazaar
{
    partial class ManagerPage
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
            btnStock = new Button();
            btnEmp = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnHome = new Button();
            SuspendLayout();
            // 
            // btnStock
            // 
            btnStock.Location = new Point(491, 28);
            btnStock.Name = "btnStock";
            btnStock.Size = new Size(145, 44);
            btnStock.TabIndex = 8;
            btnStock.Text = "Stock";
            btnStock.UseVisualStyleBackColor = true;
            // 
            // btnEmp
            // 
            btnEmp.Location = new Point(340, 28);
            btnEmp.Name = "btnEmp";
            btnEmp.Size = new Size(145, 44);
            btnEmp.TabIndex = 7;
            btnEmp.Text = "Employees";
            btnEmp.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(133, 40);
            label1.Name = "label1";
            label1.Size = new Size(40, 20);
            label1.TabIndex = 9;
            label1.Text = "logo";
            // 
            // label2
            // 
            label2.AllowDrop = true;
            label2.Location = new Point(364, 188);
            label2.Name = "label2";
            label2.Size = new Size(83, 65);
            label2.TabIndex = 10;
            label2.Text = "no. of employees / week";
            // 
            // label3
            // 
            label3.AllowDrop = true;
            label3.Location = new Point(236, 188);
            label3.Name = "label3";
            label3.Size = new Size(62, 65);
            label3.TabIndex = 11;
            label3.Text = "total hours worked";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(498, 206);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 12;
            label4.Text = "types of shifts";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(359, 113);
            label5.Name = "label5";
            label5.Size = new Size(88, 28);
            label5.TabIndex = 13;
            label5.Text = "Statistics";
            // 
            // btnHome
            // 
            btnHome.Location = new Point(189, 28);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(145, 44);
            btnHome.TabIndex = 14;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            // 
            // ManagerPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHome);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnStock);
            Controls.Add(btnEmp);
            Name = "ManagerPage";
            Text = "ManagerPage - Home";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStock;
        private Button btnEmp;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnHome;
    }
}