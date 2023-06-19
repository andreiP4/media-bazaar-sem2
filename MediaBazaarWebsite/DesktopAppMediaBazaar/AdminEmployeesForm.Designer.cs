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
			lbxEmployees.Size = new Size(795, 823);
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
			panel1.TabIndex = 10;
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
			btnDepartments.Click += btnDepartments_Click_1;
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
			// AdminEmployeesForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2942, 1837);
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
		private Button buttonVacations;
		private Button btnHome;
		private Button btnCancelledShifts;
		private Button btnLogout;
		private Button btnDepartments;
		private Button btnEmployees;
		private Button btnShifts;
	}
}