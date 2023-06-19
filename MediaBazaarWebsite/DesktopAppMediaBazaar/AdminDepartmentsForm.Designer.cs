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
			lbDepartments = new ListBox();
			tbDepartmentName = new TextBox();
			btnAddDepartment = new Button();
			panel1 = new Panel();
			buttonVacations = new Button();
			btnHome = new Button();
			btnCancelledShifts = new Button();
			btnLogout = new Button();
			btnDepartments = new Button();
			btnEmployees = new Button();
			btnShifts = new Button();
			panel1.SuspendLayout();
			SuspendLayout();
			// 
			// lbDepartments
			// 
			lbDepartments.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			lbDepartments.FormattingEnabled = true;
			lbDepartments.ItemHeight = 39;
			lbDepartments.Location = new Point(527, 119);
			lbDepartments.Margin = new Padding(6);
			lbDepartments.Name = "lbDepartments";
			lbDepartments.Size = new Size(751, 706);
			lbDepartments.TabIndex = 6;
			// 
			// tbDepartmentName
			// 
			tbDepartmentName.Font = new Font("Century Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
			tbDepartmentName.Location = new Point(592, 988);
			tbDepartmentName.Margin = new Padding(6);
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
			// panel1
			// 
			panel1.BackColor = Color.FromArgb(64, 64, 64);
			panel1.Controls.Add(buttonVacations);
			panel1.Controls.Add(btnHome);
			panel1.Controls.Add(btnCancelledShifts);
			panel1.Controls.Add(btnLogout);
			panel1.Controls.Add(btnDepartments);
			panel1.Controls.Add(btnEmployees);
			panel1.Controls.Add(btnShifts);
			panel1.Location = new Point(0, 0);
			panel1.Margin = new Padding(0);
			panel1.Name = "panel1";
			panel1.Size = new Size(464, 1845);
			panel1.TabIndex = 13;
			// 
			// buttonVacations
			// 
			buttonVacations.BackColor = Color.Goldenrod;
			buttonVacations.FlatStyle = FlatStyle.Flat;
			buttonVacations.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
			buttonVacations.ForeColor = Color.White;
			buttonVacations.Location = new Point(11, 1003);
			buttonVacations.Margin = new Padding(6);
			buttonVacations.Name = "buttonVacations";
			buttonVacations.Size = new Size(442, 149);
			buttonVacations.TabIndex = 19;
			buttonVacations.Text = "Vacations";
			buttonVacations.UseVisualStyleBackColor = false;
			buttonVacations.Click += buttonVacations_Click;
			// 
			// btnHome
			// 
			btnHome.BackColor = Color.Indigo;
			btnHome.FlatStyle = FlatStyle.Flat;
			btnHome.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
			btnHome.ForeColor = Color.White;
			btnHome.Location = new Point(11, 43);
			btnHome.Margin = new Padding(6);
			btnHome.Name = "btnHome";
			btnHome.Size = new Size(442, 149);
			btnHome.TabIndex = 18;
			btnHome.Text = "Announcements";
			btnHome.UseVisualStyleBackColor = false;
			btnHome.Click += btnHome_Click;
			// 
			// btnCancelledShifts
			// 
			btnCancelledShifts.BackColor = Color.YellowGreen;
			btnCancelledShifts.FlatStyle = FlatStyle.Flat;
			btnCancelledShifts.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
			btnCancelledShifts.ForeColor = Color.White;
			btnCancelledShifts.Location = new Point(11, 811);
			btnCancelledShifts.Margin = new Padding(6);
			btnCancelledShifts.Name = "btnCancelledShifts";
			btnCancelledShifts.Size = new Size(442, 149);
			btnCancelledShifts.TabIndex = 15;
			btnCancelledShifts.Text = "Cancelled shifts";
			btnCancelledShifts.UseVisualStyleBackColor = false;
			btnCancelledShifts.Click += btnCancelledShifts_Click_1;
			// 
			// btnLogout
			// 
			btnLogout.BackColor = Color.IndianRed;
			btnLogout.FlatStyle = FlatStyle.Flat;
			btnLogout.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
			btnLogout.ForeColor = Color.White;
			btnLogout.Location = new Point(11, 1653);
			btnLogout.Margin = new Padding(6);
			btnLogout.Name = "btnLogout";
			btnLogout.Size = new Size(442, 149);
			btnLogout.TabIndex = 13;
			btnLogout.Text = "Log out";
			btnLogout.UseVisualStyleBackColor = false;
			btnLogout.Click += btnLogout_Click_1;
			// 
			// btnDepartments
			// 
			btnDepartments.BackColor = Color.LightSeaGreen;
			btnDepartments.FlatStyle = FlatStyle.Flat;
			btnDepartments.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
			btnDepartments.ForeColor = Color.White;
			btnDepartments.Location = new Point(11, 427);
			btnDepartments.Margin = new Padding(6);
			btnDepartments.Name = "btnDepartments";
			btnDepartments.Size = new Size(442, 149);
			btnDepartments.TabIndex = 3;
			btnDepartments.Text = "Departments";
			btnDepartments.UseVisualStyleBackColor = false;
			// 
			// btnEmployees
			// 
			btnEmployees.BackColor = Color.RoyalBlue;
			btnEmployees.FlatStyle = FlatStyle.Flat;
			btnEmployees.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
			btnEmployees.ForeColor = Color.White;
			btnEmployees.Location = new Point(11, 235);
			btnEmployees.Margin = new Padding(6);
			btnEmployees.Name = "btnEmployees";
			btnEmployees.Size = new Size(442, 149);
			btnEmployees.TabIndex = 1;
			btnEmployees.Text = "Employees";
			btnEmployees.UseVisualStyleBackColor = false;
			btnEmployees.Click += btnEmployees_Click_1;
			// 
			// btnShifts
			// 
			btnShifts.BackColor = Color.MediumSeaGreen;
			btnShifts.FlatStyle = FlatStyle.Flat;
			btnShifts.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
			btnShifts.ForeColor = Color.White;
			btnShifts.Location = new Point(11, 619);
			btnShifts.Margin = new Padding(6);
			btnShifts.Name = "btnShifts";
			btnShifts.Size = new Size(442, 149);
			btnShifts.TabIndex = 2;
			btnShifts.Text = "Shifts";
			btnShifts.UseVisualStyleBackColor = false;
			btnShifts.Click += btnShifts_Click_1;
			// 
			// AdminDepartmentsForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2942, 1837);
			Controls.Add(panel1);
			Controls.Add(btnAddDepartment);
			Controls.Add(tbDepartmentName);
			Controls.Add(lbDepartments);
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Margin = new Padding(6);
			Name = "AdminDepartmentsForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Departments";
			panel1.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion
		private ListBox lbDepartments;
		private TextBox tbDepartmentName;
		private Button btnAddDepartment;
		private Panel panel1;
		private Button buttonVacations;
		private Button btnHome;
		private Button btnCancelledShifts;
		private Button btnLogout;
		private Button btnDepartments;
		private Button btnEmployees;
		private Button btnShifts;
	}
}