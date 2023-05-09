namespace DesktopAppMediaBazaar
{
	partial class AdminEmployeesForm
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
			tbxSearch = new TextBox();
			btnSearch = new Button();
			btnEmployeeDetails = new Button();
			btnDelete = new Button();
			btnAdd = new Button();
			lbxEmployees = new ListBox();
			btnReset = new Button();
			panel1 = new Panel();
			btnLogout = new Button();
			btnDepartments = new Button();
			btnEmployees = new Button();
			btnShifts = new Button();
			btnCancelledShifts = new Button();
			panel1.SuspendLayout();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
			label1.Location = new Point(1241, 79);
			label1.Margin = new Padding(4, 0, 4, 0);
			label1.Name = "label1";
			label1.Size = new Size(441, 62);
			label1.TabIndex = 0;
			label1.Text = "Employees Page";
			// 
			// tbxSearch
			// 
			tbxSearch.Font = new Font("Century Gothic", 13F, FontStyle.Regular, GraphicsUnit.Point);
			tbxSearch.Location = new Point(678, 198);
			tbxSearch.Margin = new Padding(4, 2, 4, 2);
			tbxSearch.Name = "tbxSearch";
			tbxSearch.Size = new Size(795, 50);
			tbxSearch.TabIndex = 1;
			// 
			// btnSearch
			// 
			btnSearch.BackColor = Color.SeaGreen;
			btnSearch.FlatStyle = FlatStyle.Flat;
			btnSearch.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnSearch.ForeColor = Color.White;
			btnSearch.Location = new Point(1683, 228);
			btnSearch.Margin = new Padding(4, 2, 4, 2);
			btnSearch.Name = "btnSearch";
			btnSearch.Size = new Size(243, 81);
			btnSearch.TabIndex = 2;
			btnSearch.Text = "Search";
			btnSearch.UseVisualStyleBackColor = false;
			btnSearch.Click += btnSearch_Click;
			// 
			// btnEmployeeDetails
			// 
			btnEmployeeDetails.BackColor = Color.FromArgb(64, 64, 64);
			btnEmployeeDetails.FlatStyle = FlatStyle.Flat;
			btnEmployeeDetails.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnEmployeeDetails.ForeColor = Color.White;
			btnEmployeeDetails.Location = new Point(1684, 350);
			btnEmployeeDetails.Margin = new Padding(4, 2, 4, 2);
			btnEmployeeDetails.Name = "btnEmployeeDetails";
			btnEmployeeDetails.Size = new Size(570, 177);
			btnEmployeeDetails.TabIndex = 3;
			btnEmployeeDetails.Text = "View details of the selected employee";
			btnEmployeeDetails.UseVisualStyleBackColor = false;
			btnEmployeeDetails.Click += btnEmployeeDetails_Click;
			// 
			// btnDelete
			// 
			btnDelete.BackColor = Color.FromArgb(64, 64, 64);
			btnDelete.FlatStyle = FlatStyle.Flat;
			btnDelete.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnDelete.ForeColor = Color.White;
			btnDelete.Location = new Point(1684, 934);
			btnDelete.Margin = new Padding(4, 2, 4, 2);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(570, 183);
			btnDelete.TabIndex = 4;
			btnDelete.Text = "Delete selected employee";
			btnDelete.UseVisualStyleBackColor = false;
			btnDelete.Click += btnDelete_Click;
			// 
			// btnAdd
			// 
			btnAdd.BackColor = Color.FromArgb(64, 64, 64);
			btnAdd.FlatStyle = FlatStyle.Flat;
			btnAdd.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnAdd.ForeColor = Color.White;
			btnAdd.Location = new Point(1684, 629);
			btnAdd.Margin = new Padding(4, 2, 4, 2);
			btnAdd.Name = "btnAdd";
			btnAdd.Size = new Size(570, 175);
			btnAdd.TabIndex = 5;
			btnAdd.Text = "Add a new employee";
			btnAdd.UseVisualStyleBackColor = false;
			btnAdd.Click += btnAdd_Click;
			// 
			// lbxEmployees
			// 
			lbxEmployees.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			lbxEmployees.FormattingEnabled = true;
			lbxEmployees.ItemHeight = 39;
			lbxEmployees.Location = new Point(678, 292);
			lbxEmployees.Margin = new Padding(4, 2, 4, 2);
			lbxEmployees.Name = "lbxEmployees";
			lbxEmployees.Size = new Size(795, 862);
			lbxEmployees.TabIndex = 6;
			// 
			// btnReset
			// 
			btnReset.BackColor = Color.IndianRed;
			btnReset.FlatStyle = FlatStyle.Flat;
			btnReset.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnReset.ForeColor = Color.White;
			btnReset.Location = new Point(2011, 228);
			btnReset.Margin = new Padding(4, 2, 4, 2);
			btnReset.Name = "btnReset";
			btnReset.Size = new Size(243, 81);
			btnReset.TabIndex = 7;
			btnReset.Text = "Clear";
			btnReset.UseVisualStyleBackColor = false;
			btnReset.Click += btnReset_Click;
			// 
			// panel1
			// 
			panel1.BackColor = Color.FromArgb(64, 64, 64);
			panel1.Controls.Add(btnCancelledShifts);
			panel1.Controls.Add(btnLogout);
			panel1.Controls.Add(btnDepartments);
			panel1.Controls.Add(btnEmployees);
			panel1.Controls.Add(btnShifts);
			panel1.Location = new Point(2, 2);
			panel1.Margin = new Padding(4, 2, 4, 2);
			panel1.Name = "panel1";
			panel1.Size = new Size(410, 1370);
			panel1.TabIndex = 8;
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
			// btnCancelledShifts
			// 
			btnCancelledShifts.BackColor = Color.DarkOrange;
			btnCancelledShifts.FlatStyle = FlatStyle.Flat;
			btnCancelledShifts.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
			btnCancelledShifts.ForeColor = Color.White;
			btnCancelledShifts.Location = new Point(-10, 907);
			btnCancelledShifts.Margin = new Padding(6);
			btnCancelledShifts.Name = "btnCancelledShifts";
			btnCancelledShifts.Size = new Size(420, 160);
			btnCancelledShifts.TabIndex = 15;
			btnCancelledShifts.Text = "Cancelled shifts";
			btnCancelledShifts.UseVisualStyleBackColor = false;
			btnCancelledShifts.Click += btnCancelledShifts_Click;
			// 
			// AdminEmployeesForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2498, 1374);
			Controls.Add(panel1);
			Controls.Add(btnReset);
			Controls.Add(lbxEmployees);
			Controls.Add(btnAdd);
			Controls.Add(btnDelete);
			Controls.Add(btnEmployeeDetails);
			Controls.Add(btnSearch);
			Controls.Add(tbxSearch);
			Controls.Add(label1);
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Margin = new Padding(4, 2, 4, 2);
			Name = "AdminEmployeesForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "AdminEmployeesForm";
			FormClosing += AdminEmployeesForm_FormClosing;
			panel1.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private TextBox tbxSearch;
		private Button btnSearch;
		private Button btnEmployeeDetails;
		private Button btnDelete;
		private Button btnAdd;
		private ListBox lbxEmployees;
		private Button btnReset;
		private Panel panel1;
		private Button btnLogout;
		private Button btnDepartments;
		private Button btnEmployees;
		private Button btnShifts;
		private Button btnCancelledShifts;
	}
}