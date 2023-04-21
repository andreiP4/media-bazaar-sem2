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
			btnLogout = new Button();
			btnDepartments = new Button();
			btnEmployees = new Button();
			btnShifts = new Button();
			lbDepartments = new ListBox();
			tbDepartmentName = new TextBox();
			btnAddDepartment = new Button();
			btnCancelledShifts = new Button();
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
			panel1.Location = new Point(0, 2);
			panel1.Margin = new Padding(4, 2, 4, 2);
			panel1.Name = "panel1";
			panel1.Size = new Size(410, 1370);
			panel1.TabIndex = 4;
			// 
			// btnLogout
			// 
			btnLogout.BackColor = Color.IndianRed;
			btnLogout.FlatStyle = FlatStyle.Flat;
			btnLogout.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
			btnLogout.ForeColor = Color.White;
			btnLogout.Location = new Point(-6, 1116);
			btnLogout.Margin = new Padding(6, 6, 6, 6);
			btnLogout.Name = "btnLogout";
			btnLogout.Size = new Size(420, 160);
			btnLogout.TabIndex = 13;
			btnLogout.Text = "Log out";
			btnLogout.UseVisualStyleBackColor = false;
			// 
			// btnDepartments
			// 
			btnDepartments.BackColor = Color.MediumTurquoise;
			btnDepartments.FlatStyle = FlatStyle.Flat;
			btnDepartments.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
			btnDepartments.ForeColor = Color.White;
			btnDepartments.Location = new Point(-6, 704);
			btnDepartments.Margin = new Padding(6, 6, 6, 6);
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
			// lbDepartments
			// 
			lbDepartments.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			lbDepartments.FormattingEnabled = true;
			lbDepartments.ItemHeight = 39;
			lbDepartments.Location = new Point(527, 119);
			lbDepartments.Margin = new Padding(6, 6, 6, 6);
			lbDepartments.Name = "lbDepartments";
			lbDepartments.Size = new Size(751, 745);
			lbDepartments.TabIndex = 6;
			// 
			// tbDepartmentName
			// 
			tbDepartmentName.Font = new Font("Century Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
			tbDepartmentName.Location = new Point(592, 988);
			tbDepartmentName.Margin = new Padding(6, 6, 6, 6);
			tbDepartmentName.Name = "tbDepartmentName";
			tbDepartmentName.Size = new Size(580, 54);
			tbDepartmentName.TabIndex = 7;
			// 
			// btnAddDepartment
			// 
			btnAddDepartment.BackColor = Color.MediumSeaGreen;
			btnAddDepartment.FlatStyle = FlatStyle.Flat;
			btnAddDepartment.Font = new Font("Century Gothic", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnAddDepartment.ForeColor = Color.White;
			btnAddDepartment.Location = new Point(730, 1118);
			btnAddDepartment.Margin = new Padding(4, 2, 4, 2);
			btnAddDepartment.Name = "btnAddDepartment";
			btnAddDepartment.Size = new Size(312, 126);
			btnAddDepartment.TabIndex = 12;
			btnAddDepartment.Text = "Add department";
			btnAddDepartment.UseVisualStyleBackColor = false;
			btnAddDepartment.Click += btnAddDepartment_Click;
			// 
			// btnCancelledShifts
			// 
			btnCancelledShifts.BackColor = Color.DarkOrange;
			btnCancelledShifts.FlatStyle = FlatStyle.Flat;
			btnCancelledShifts.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
			btnCancelledShifts.ForeColor = Color.White;
			btnCancelledShifts.Location = new Point(-6, 913);
			btnCancelledShifts.Margin = new Padding(6);
			btnCancelledShifts.Name = "btnCancelledShifts";
			btnCancelledShifts.Size = new Size(416, 160);
			btnCancelledShifts.TabIndex = 15;
			btnCancelledShifts.Text = "Cancelled shifts";
			btnCancelledShifts.UseVisualStyleBackColor = false;
			btnCancelledShifts.Click += btnCancelledShifts_Click;
			// 
			// AdminDepartmentsForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2498, 1374);
			Controls.Add(btnAddDepartment);
			Controls.Add(tbDepartmentName);
			Controls.Add(lbDepartments);
			Controls.Add(panel1);
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Margin = new Padding(6, 6, 6, 6);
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