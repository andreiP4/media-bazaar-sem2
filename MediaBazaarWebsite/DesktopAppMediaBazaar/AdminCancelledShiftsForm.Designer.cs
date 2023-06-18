namespace DesktopAppMediaBazaar
{
    partial class AdminCancelledShiftsForm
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
            panel1 = new Panel();
            btnCancelledShifts = new Button();
            btnLogout = new Button();
            btnDepartments = new Button();
            btnEmployees = new Button();
            btnShifts = new Button();
            label1 = new Label();
            lbxCancelledShifts = new ListBox();
            labelShift = new Label();
            labelReason = new Label();
            labelNewEmp = new Label();
            btnAssign = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            btnMarkViewed = new Button();
            labelAssignedEmpName = new Label();
            labelStatus = new Label();
            label7 = new Label();
            label2 = new Label();
            label8 = new Label();
            label9 = new Label();
            btnShowAll = new Button();
            rbtnPast = new RadioButton();
            rbtnCurrent = new RadioButton();
            rbtnViewed = new RadioButton();
            rbtnSent = new RadioButton();
            rbtnNotAssigned = new RadioButton();
            rbtnAssigned = new RadioButton();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.Controls.Add(btnCancelledShifts);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnDepartments);
            panel1.Controls.Add(btnEmployees);
            panel1.Controls.Add(btnShifts);
            panel1.Location = new Point(3, 2);
            panel1.Margin = new Padding(4, 2, 4, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(410, 1370);
            panel1.TabIndex = 9;
            // 
            // btnCancelledShifts
            // 
            btnCancelledShifts.BackColor = Color.DarkOrange;
            btnCancelledShifts.FlatStyle = FlatStyle.Flat;
            btnCancelledShifts.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnCancelledShifts.ForeColor = Color.White;
            btnCancelledShifts.Location = new Point(-6, 902);
            btnCancelledShifts.Margin = new Padding(6);
            btnCancelledShifts.Name = "btnCancelledShifts";
            btnCancelledShifts.Size = new Size(416, 160);
            btnCancelledShifts.TabIndex = 14;
            btnCancelledShifts.Text = "Cancelled shifts";
            btnCancelledShifts.UseVisualStyleBackColor = false;
            btnCancelledShifts.Click += btnCancelledShifts_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.IndianRed;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(-6, 1116);
            btnLogout.Margin = new Padding(6);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(420, 160);
            btnLogout.TabIndex = 13;
            btnLogout.Text = "Log out";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnDepartments
            // 
            btnDepartments.BackColor = Color.MediumTurquoise;
            btnDepartments.FlatStyle = FlatStyle.Flat;
            btnDepartments.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnDepartments.ForeColor = Color.White;
            btnDepartments.Location = new Point(-6, 704);
            btnDepartments.Margin = new Padding(6);
            btnDepartments.Name = "btnDepartments";
            btnDepartments.Size = new Size(420, 160);
            btnDepartments.TabIndex = 3;
            btnDepartments.Text = "Departments";
            btnDepartments.UseVisualStyleBackColor = false;
            btnDepartments.Click += btnDepartments_Click;
            // 
            // btnEmployees
            // 
            btnEmployees.BackColor = Color.Teal;
            btnEmployees.FlatStyle = FlatStyle.Flat;
            btnEmployees.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            btnEmployees.ForeColor = Color.White;
            btnEmployees.Location = new Point(-6, 292);
            btnEmployees.Margin = new Padding(4, 2, 4, 2);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(416, 154);
            btnEmployees.TabIndex = 1;
            btnEmployees.Text = "Employees";
            btnEmployees.UseVisualStyleBackColor = false;
            btnEmployees.Click += btnEmployees_Click;
            // 
            // btnShifts
            // 
            btnShifts.BackColor = Color.MediumSeaGreen;
            btnShifts.FlatStyle = FlatStyle.Flat;
            btnShifts.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            btnShifts.ForeColor = Color.White;
            btnShifts.Location = new Point(-9, 493);
            btnShifts.Margin = new Padding(4, 2, 4, 2);
            btnShifts.Name = "btnShifts";
            btnShifts.Size = new Size(420, 160);
            btnShifts.TabIndex = 2;
            btnShifts.Text = "Shifts";
            btnShifts.UseVisualStyleBackColor = false;
            btnShifts.Click += btnShifts_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(1088, 44);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(572, 62);
            label1.TabIndex = 10;
            label1.Text = "Cancelled Shifts Page";
            // 
            // lbxCancelledShifts
            // 
            lbxCancelledShifts.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lbxCancelledShifts.FormattingEnabled = true;
            lbxCancelledShifts.ItemHeight = 39;
            lbxCancelledShifts.Location = new Point(519, 319);
            lbxCancelledShifts.Name = "lbxCancelledShifts";
            lbxCancelledShifts.Size = new Size(747, 745);
            lbxCancelledShifts.TabIndex = 17;
            lbxCancelledShifts.SelectedIndexChanged += lbxCancelledShifts_SelectedIndexChanged;
            // 
            // labelShift
            // 
            labelShift.AutoSize = true;
            labelShift.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Bold, GraphicsUnit.Point);
            labelShift.Location = new Point(1550, 361);
            labelShift.Name = "labelShift";
            labelShift.Size = new Size(0, 44);
            labelShift.TabIndex = 14;
            // 
            // labelReason
            // 
            labelReason.AutoSize = true;
            labelReason.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Bold, GraphicsUnit.Point);
            labelReason.Location = new Point(1556, 623);
            labelReason.Name = "labelReason";
            labelReason.Size = new Size(0, 44);
            labelReason.TabIndex = 13;
            // 
            // labelNewEmp
            // 
            labelNewEmp.AutoSize = true;
            labelNewEmp.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Bold, GraphicsUnit.Point);
            labelNewEmp.Location = new Point(1840, 543);
            labelNewEmp.Name = "labelNewEmp";
            labelNewEmp.Size = new Size(0, 44);
            labelNewEmp.TabIndex = 12;
            // 
            // btnAssign
            // 
            btnAssign.BackColor = Color.DodgerBlue;
            btnAssign.FlatStyle = FlatStyle.Flat;
            btnAssign.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point);
            btnAssign.ForeColor = Color.White;
            btnAssign.Location = new Point(1769, 774);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(483, 114);
            btnAssign.TabIndex = 8;
            btnAssign.Text = "Assign a new employee";
            btnAssign.UseVisualStyleBackColor = false;
            btnAssign.Visible = false;
            btnAssign.Click += btnAssign_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(1373, 623);
            label6.Name = "label6";
            label6.Size = new Size(168, 45);
            label6.TabIndex = 6;
            label6.Text = "Reason:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(1373, 543);
            label5.Name = "label5";
            label5.Size = new Size(467, 45);
            label5.TabIndex = 5;
            label5.Text = "New employee's name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(1373, 451);
            label4.Name = "label4";
            label4.Size = new Size(546, 45);
            label4.TabIndex = 3;
            label4.Text = "Assigned employee's name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(1373, 361);
            label3.Name = "label3";
            label3.Size = new Size(167, 45);
            label3.TabIndex = 1;
            label3.Text = "Shift on:";
            // 
            // btnMarkViewed
            // 
            btnMarkViewed.BackColor = Color.LimeGreen;
            btnMarkViewed.FlatStyle = FlatStyle.Flat;
            btnMarkViewed.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point);
            btnMarkViewed.ForeColor = Color.White;
            btnMarkViewed.Location = new Point(1373, 774);
            btnMarkViewed.Name = "btnMarkViewed";
            btnMarkViewed.Size = new Size(364, 114);
            btnMarkViewed.TabIndex = 9;
            btnMarkViewed.Text = "Mark as viewed";
            btnMarkViewed.UseVisualStyleBackColor = false;
            btnMarkViewed.Visible = false;
            btnMarkViewed.Click += btnMarkViewed_Click;
            // 
            // labelAssignedEmpName
            // 
            labelAssignedEmpName.AutoSize = true;
            labelAssignedEmpName.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Bold, GraphicsUnit.Point);
            labelAssignedEmpName.Location = new Point(1925, 452);
            labelAssignedEmpName.Name = "labelAssignedEmpName";
            labelAssignedEmpName.Size = new Size(0, 44);
            labelAssignedEmpName.TabIndex = 17;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Bold, GraphicsUnit.Point);
            labelStatus.Location = new Point(1540, 698);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(0, 44);
            labelStatus.TabIndex = 16;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(1373, 698);
            label7.Name = "label7";
            label7.Size = new Size(142, 45);
            label7.TabIndex = 15;
            label7.Text = "Status:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(519, 127);
            label2.Name = "label2";
            label2.Size = new Size(124, 45);
            label2.TabIndex = 18;
            label2.Text = "Date:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(815, 127);
            label8.Name = "label8";
            label8.Size = new Size(142, 45);
            label8.TabIndex = 20;
            label8.Text = "Status:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Century Gothic", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(1124, 127);
            label9.Name = "label9";
            label9.Size = new Size(355, 45);
            label9.TabIndex = 22;
            label9.Text = "A new employee:";
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = Color.RoyalBlue;
            btnShowAll.FlatStyle = FlatStyle.Flat;
            btnShowAll.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnShowAll.ForeColor = Color.White;
            btnShowAll.Location = new Point(1550, 127);
            btnShowAll.Margin = new Padding(4, 2, 4, 2);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(284, 150);
            btnShowAll.TabIndex = 24;
            btnShowAll.Text = "Show all";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // rbtnPast
            // 
            rbtnPast.AutoSize = true;
            rbtnPast.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            rbtnPast.Location = new Point(521, 185);
            rbtnPast.Name = "rbtnPast";
            rbtnPast.Size = new Size(111, 43);
            rbtnPast.TabIndex = 25;
            rbtnPast.TabStop = true;
            rbtnPast.Text = "Past";
            rbtnPast.UseVisualStyleBackColor = true;
            rbtnPast.CheckedChanged += rbtnPast_CheckedChanged;
            // 
            // rbtnCurrent
            // 
            rbtnCurrent.AutoSize = true;
            rbtnCurrent.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            rbtnCurrent.Location = new Point(521, 234);
            rbtnCurrent.Name = "rbtnCurrent";
            rbtnCurrent.Size = new Size(164, 43);
            rbtnCurrent.TabIndex = 26;
            rbtnCurrent.TabStop = true;
            rbtnCurrent.Text = "Current";
            rbtnCurrent.UseVisualStyleBackColor = true;
            rbtnCurrent.CheckedChanged += rbtnCurrent_CheckedChanged;
            // 
            // rbtnViewed
            // 
            rbtnViewed.AutoSize = true;
            rbtnViewed.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            rbtnViewed.Location = new Point(829, 234);
            rbtnViewed.Name = "rbtnViewed";
            rbtnViewed.Size = new Size(170, 43);
            rbtnViewed.TabIndex = 28;
            rbtnViewed.TabStop = true;
            rbtnViewed.Text = "Viewed";
            rbtnViewed.UseVisualStyleBackColor = true;
            rbtnViewed.CheckedChanged += rbtnViewed_CheckedChanged;
            // 
            // rbtnSent
            // 
            rbtnSent.AutoSize = true;
            rbtnSent.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            rbtnSent.Location = new Point(829, 185);
            rbtnSent.Name = "rbtnSent";
            rbtnSent.Size = new Size(115, 43);
            rbtnSent.TabIndex = 27;
            rbtnSent.TabStop = true;
            rbtnSent.Text = "Sent";
            rbtnSent.UseVisualStyleBackColor = true;
            rbtnSent.CheckedChanged += rbtnSent_CheckedChanged;
            // 
            // rbtnNotAssigned
            // 
            rbtnNotAssigned.AutoSize = true;
            rbtnNotAssigned.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            rbtnNotAssigned.Location = new Point(1124, 234);
            rbtnNotAssigned.Name = "rbtnNotAssigned";
            rbtnNotAssigned.Size = new Size(250, 43);
            rbtnNotAssigned.TabIndex = 30;
            rbtnNotAssigned.TabStop = true;
            rbtnNotAssigned.Text = "Not assigned";
            rbtnNotAssigned.UseVisualStyleBackColor = true;
            rbtnNotAssigned.CheckedChanged += rbtnNotAssigned_CheckedChanged;
            // 
            // rbtnAssigned
            // 
            rbtnAssigned.AutoSize = true;
            rbtnAssigned.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            rbtnAssigned.Location = new Point(1124, 185);
            rbtnAssigned.Name = "rbtnAssigned";
            rbtnAssigned.Size = new Size(187, 43);
            rbtnAssigned.TabIndex = 29;
            rbtnAssigned.TabStop = true;
            rbtnAssigned.Text = "Assigned";
            rbtnAssigned.UseVisualStyleBackColor = true;
            rbtnAssigned.CheckedChanged += rbtnAssigned_CheckedChanged;
            // 
            // AdminCancelledShiftsForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2498, 1374);
            Controls.Add(rbtnNotAssigned);
            Controls.Add(rbtnAssigned);
            Controls.Add(rbtnViewed);
            Controls.Add(rbtnSent);
            Controls.Add(rbtnCurrent);
            Controls.Add(rbtnPast);
            Controls.Add(btnShowAll);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label2);
            Controls.Add(btnAssign);
            Controls.Add(btnMarkViewed);
            Controls.Add(lbxCancelledShifts);
            Controls.Add(labelAssignedEmpName);
            Controls.Add(labelStatus);
            Controls.Add(label7);
            Controls.Add(labelReason);
            Controls.Add(label1);
            Controls.Add(labelShift);
            Controls.Add(panel1);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(labelNewEmp);
            Name = "AdminCancelledShiftsForm";
            Text = "AdminCancelledShiftsForm";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnLogout;
        private Button btnDepartments;
        private Button btnEmployees;
        private Button btnShifts;
        private Label label1;
        private Button btnCancelledShifts;
        private ListBox lbxCancelledShifts;
        private Label labelReason;
        private Label labelNewEmp;
        private Button btnAssign;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label labelShift;
        private Button btnMarkViewed;
        private Label labelAssignedEmpName;
        private Label labelStatus;
        private Label label7;
        private Label label2;
        private Label label8;
        private Label label9;
        private Button btnShowAll;
        private RadioButton rbtnPast;
        private RadioButton rbtnCurrent;
        private RadioButton rbtnViewed;
        private RadioButton rbtnSent;
        private RadioButton rbtnNotAssigned;
        private RadioButton rbtnAssigned;
    }
}
