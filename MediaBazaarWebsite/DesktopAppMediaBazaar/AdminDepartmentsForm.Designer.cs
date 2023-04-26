namespace DesktopAppMediaBazaar
{
    partial class AdminDepartmentsForm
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
            lbDepartments = new ListBox();
            tbDepartmentName = new TextBox();
            btnAddDepartment = new Button();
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
            panel1.Location = new Point(0, 1);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(221, 642);
            panel1.TabIndex = 4;
            // 
            // btnCancelledShifts
            // 
            btnCancelledShifts.BackColor = Color.DarkOrange;
            btnCancelledShifts.FlatStyle = FlatStyle.Flat;
            btnCancelledShifts.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnCancelledShifts.ForeColor = Color.White;
            btnCancelledShifts.Location = new Point(-3, 428);
            btnCancelledShifts.Name = "btnCancelledShifts";
            btnCancelledShifts.Size = new Size(224, 75);
            btnCancelledShifts.TabIndex = 15;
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
            btnLogout.Location = new Point(-3, 523);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(226, 75);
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
            btnDepartments.Location = new Point(-3, 330);
            btnDepartments.Name = "btnDepartments";
            btnDepartments.Size = new Size(226, 75);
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
            btnEmployees.Location = new Point(-3, 137);
            btnEmployees.Margin = new Padding(2, 1, 2, 1);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(224, 72);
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
            btnShifts.Location = new Point(-5, 231);
            btnShifts.Margin = new Padding(2, 1, 2, 1);
            btnShifts.Name = "btnShifts";
            btnShifts.Size = new Size(226, 75);
            btnShifts.TabIndex = 2;
            btnShifts.Text = "Shifts";
            btnShifts.UseVisualStyleBackColor = false;
            btnShifts.Click += btnShifts_Click;
            // 
            // lbDepartments
            // 
            lbDepartments.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lbDepartments.FormattingEnabled = true;
            lbDepartments.ItemHeight = 21;
            lbDepartments.Location = new Point(284, 56);
            lbDepartments.Name = "lbDepartments";
            lbDepartments.Size = new Size(406, 340);
            lbDepartments.TabIndex = 6;
            // 
            // tbDepartmentName
            // 
            tbDepartmentName.Font = new Font("Century Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            tbDepartmentName.Location = new Point(319, 463);
            tbDepartmentName.Name = "tbDepartmentName";
            tbDepartmentName.Size = new Size(314, 31);
            tbDepartmentName.TabIndex = 7;
            // 
            // btnAddDepartment
            // 
            btnAddDepartment.BackColor = Color.MediumSeaGreen;
            btnAddDepartment.FlatStyle = FlatStyle.Flat;
            btnAddDepartment.Font = new Font("Century Gothic", 15F, FontStyle.Regular, GraphicsUnit.Point);
            btnAddDepartment.ForeColor = Color.White;
            btnAddDepartment.Location = new Point(393, 524);
            btnAddDepartment.Margin = new Padding(2, 1, 2, 1);
            btnAddDepartment.Name = "btnAddDepartment";
            btnAddDepartment.Size = new Size(168, 59);
            btnAddDepartment.TabIndex = 12;
            btnAddDepartment.Text = "Add department";
            btnAddDepartment.UseVisualStyleBackColor = false;
            btnAddDepartment.Click += btnAddDepartment_Click;
            // 
            // AdminDepartmentsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1250, 643);
            Controls.Add(btnAddDepartment);
            Controls.Add(tbDepartmentName);
            Controls.Add(lbDepartments);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "AdminDepartmentsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Departments";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnDepartments;
        private Button btnEmployees;
        private Button btnShifts;
        private ListBox lbDepartments;
        private TextBox tbDepartmentName;
        private Button btnAddDepartment;
        private Button btnLogout;
        private Button btnCancelledShifts;
    }
}