namespace DesktopAppMediaBazaar
{
    partial class AdminPage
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
            btnShifts = new Button();
            btnSchedule = new Button();
            btnEmp = new Button();
            btnHome = new Button();
            label3 = new Label();
            listBox1 = new ListBox();
            listBox2 = new ListBox();
            listBox3 = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 35);
            label1.Name = "label1";
            label1.Size = new Size(40, 20);
            label1.TabIndex = 8;
            label1.Text = "logo";
            // 
            // btnShifts
            // 
            btnShifts.Location = new Point(573, 23);
            btnShifts.Name = "btnShifts";
            btnShifts.Size = new Size(145, 44);
            btnShifts.TabIndex = 7;
            btnShifts.Text = "Shifts";
            btnShifts.UseVisualStyleBackColor = true;
            // 
            // btnSchedule
            // 
            btnSchedule.Location = new Point(422, 23);
            btnSchedule.Name = "btnSchedule";
            btnSchedule.Size = new Size(145, 44);
            btnSchedule.TabIndex = 6;
            btnSchedule.Text = "Schedule";
            btnSchedule.UseVisualStyleBackColor = true;
            // 
            // btnEmp
            // 
            btnEmp.Location = new Point(271, 23);
            btnEmp.Name = "btnEmp";
            btnEmp.Size = new Size(145, 44);
            btnEmp.TabIndex = 5;
            btnEmp.Text = "Employees";
            btnEmp.UseVisualStyleBackColor = true;
            // 
            // btnHome
            // 
            btnHome.Location = new Point(120, 23);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(145, 44);
            btnHome.TabIndex = 10;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(374, 148);
            label3.Name = "label3";
            label3.Size = new Size(63, 28);
            label3.TabIndex = 11;
            label3.Text = "News:";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 20;
            listBox1.Location = new Point(217, 208);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(115, 124);
            listBox1.TabIndex = 12;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 20;
            listBox2.Location = new Point(352, 208);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(115, 124);
            listBox2.TabIndex = 13;
            // 
            // listBox3
            // 
            listBox3.FormattingEnabled = true;
            listBox3.ItemHeight = 20;
            listBox3.Location = new Point(489, 208);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(115, 124);
            listBox3.TabIndex = 14;
            // 
            // AdminPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBox3);
            Controls.Add(listBox2);
            Controls.Add(listBox1);
            Controls.Add(label3);
            Controls.Add(btnHome);
            Controls.Add(label1);
            Controls.Add(btnShifts);
            Controls.Add(btnSchedule);
            Controls.Add(btnEmp);
            Name = "AdminPage";
            Text = "Home - Admin View";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button btnShifts;
        private Button btnSchedule;
        private Button btnEmp;
        private Button btnHome;
        private Label label3;
        private ListBox listBox1;
        private ListBox listBox2;
        private ListBox listBox3;
    }
}