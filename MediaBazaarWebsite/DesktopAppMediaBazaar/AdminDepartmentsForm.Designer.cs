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
			this.lbDepartments = new System.Windows.Forms.ListBox();
			this.tbDepartmentName = new System.Windows.Forms.TextBox();
			this.btnAddDepartment = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.buttonVacations = new System.Windows.Forms.Button();
			this.btnHome = new System.Windows.Forms.Button();
			this.btnCancelledShifts = new System.Windows.Forms.Button();
			this.btnLogout = new System.Windows.Forms.Button();
			this.btnDepartments = new System.Windows.Forms.Button();
			this.btnEmployees = new System.Windows.Forms.Button();
			this.btnShifts = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// lbDepartments
			// 
			this.lbDepartments.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.lbDepartments.FormattingEnabled = true;
			this.lbDepartments.ItemHeight = 21;
			this.lbDepartments.Location = new System.Drawing.Point(284, 119);
			this.lbDepartments.Name = "lbDepartments";
			this.lbDepartments.Size = new System.Drawing.Size(406, 424);
			this.lbDepartments.TabIndex = 6;
			// 
			// tbDepartmentName
			// 
			this.tbDepartmentName.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.tbDepartmentName.Location = new System.Drawing.Point(804, 200);
			this.tbDepartmentName.Name = "tbDepartmentName";
			this.tbDepartmentName.Size = new System.Drawing.Size(209, 31);
			this.tbDepartmentName.TabIndex = 7;
			// 
			// btnAddDepartment
			// 
			this.btnAddDepartment.BackColor = System.Drawing.Color.MediumSeaGreen;
			this.btnAddDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAddDepartment.Font = new System.Drawing.Font("Century Gothic", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.btnAddDepartment.ForeColor = System.Drawing.Color.White;
			this.btnAddDepartment.Location = new System.Drawing.Point(804, 249);
			this.btnAddDepartment.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.btnAddDepartment.Name = "btnAddDepartment";
			this.btnAddDepartment.Size = new System.Drawing.Size(209, 59);
			this.btnAddDepartment.TabIndex = 12;
			this.btnAddDepartment.Text = "Add department";
			this.btnAddDepartment.UseVisualStyleBackColor = false;
			this.btnAddDepartment.Click += new System.EventHandler(this.btnAddDepartment_Click);
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.panel1.Controls.Add(this.buttonVacations);
			this.panel1.Controls.Add(this.btnHome);
			this.panel1.Controls.Add(this.btnCancelledShifts);
			this.panel1.Controls.Add(this.btnLogout);
			this.panel1.Controls.Add(this.btnDepartments);
			this.panel1.Controls.Add(this.btnEmployees);
			this.panel1.Controls.Add(this.btnShifts);
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Margin = new System.Windows.Forms.Padding(0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(250, 865);
			this.panel1.TabIndex = 13;
			// 
			// buttonVacations
			// 
			this.buttonVacations.BackColor = System.Drawing.Color.Goldenrod;
			this.buttonVacations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonVacations.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.buttonVacations.ForeColor = System.Drawing.Color.White;
			this.buttonVacations.Location = new System.Drawing.Point(6, 470);
			this.buttonVacations.Name = "buttonVacations";
			this.buttonVacations.Size = new System.Drawing.Size(238, 70);
			this.buttonVacations.TabIndex = 19;
			this.buttonVacations.Text = "Vacations";
			this.buttonVacations.UseVisualStyleBackColor = false;
			this.buttonVacations.Click += new System.EventHandler(this.buttonVacations_Click);
			// 
			// btnHome
			// 
			this.btnHome.BackColor = System.Drawing.Color.Indigo;
			this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnHome.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnHome.ForeColor = System.Drawing.Color.White;
			this.btnHome.Location = new System.Drawing.Point(6, 20);
			this.btnHome.Name = "btnHome";
			this.btnHome.Size = new System.Drawing.Size(238, 70);
			this.btnHome.TabIndex = 18;
			this.btnHome.Text = "Announcements";
			this.btnHome.UseVisualStyleBackColor = false;
			this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
			// 
			// btnCancelledShifts
			// 
			this.btnCancelledShifts.BackColor = System.Drawing.Color.YellowGreen;
			this.btnCancelledShifts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnCancelledShifts.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnCancelledShifts.ForeColor = System.Drawing.Color.White;
			this.btnCancelledShifts.Location = new System.Drawing.Point(6, 380);
			this.btnCancelledShifts.Name = "btnCancelledShifts";
			this.btnCancelledShifts.Size = new System.Drawing.Size(238, 70);
			this.btnCancelledShifts.TabIndex = 15;
			this.btnCancelledShifts.Text = "Cancelled shifts";
			this.btnCancelledShifts.UseVisualStyleBackColor = false;
			this.btnCancelledShifts.Click += new System.EventHandler(this.btnCancelledShifts_Click);
			// 
			// btnLogout
			// 
			this.btnLogout.BackColor = System.Drawing.Color.IndianRed;
			this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnLogout.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnLogout.ForeColor = System.Drawing.Color.White;
			this.btnLogout.Location = new System.Drawing.Point(6, 775);
			this.btnLogout.Name = "btnLogout";
			this.btnLogout.Size = new System.Drawing.Size(238, 70);
			this.btnLogout.TabIndex = 13;
			this.btnLogout.Text = "Log out";
			this.btnLogout.UseVisualStyleBackColor = false;
			this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
			// 
			// btnDepartments
			// 
			this.btnDepartments.BackColor = System.Drawing.Color.LightSeaGreen;
			this.btnDepartments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDepartments.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnDepartments.ForeColor = System.Drawing.Color.White;
			this.btnDepartments.Location = new System.Drawing.Point(6, 200);
			this.btnDepartments.Name = "btnDepartments";
			this.btnDepartments.Size = new System.Drawing.Size(238, 70);
			this.btnDepartments.TabIndex = 3;
			this.btnDepartments.Text = "Departments";
			this.btnDepartments.UseVisualStyleBackColor = false;
			this.btnDepartments.Click += new System.EventHandler(this.btnDepartments_Click);
			// 
			// btnEmployees
			// 
			this.btnEmployees.BackColor = System.Drawing.Color.RoyalBlue;
			this.btnEmployees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnEmployees.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnEmployees.ForeColor = System.Drawing.Color.White;
			this.btnEmployees.Location = new System.Drawing.Point(6, 110);
			this.btnEmployees.Name = "btnEmployees";
			this.btnEmployees.Size = new System.Drawing.Size(238, 70);
			this.btnEmployees.TabIndex = 1;
			this.btnEmployees.Text = "Employees";
			this.btnEmployees.UseVisualStyleBackColor = false;
			this.btnEmployees.Click += new System.EventHandler(this.btnEmployees_Click);
			// 
			// btnShifts
			// 
			this.btnShifts.BackColor = System.Drawing.Color.MediumSeaGreen;
			this.btnShifts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnShifts.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnShifts.ForeColor = System.Drawing.Color.White;
			this.btnShifts.Location = new System.Drawing.Point(6, 290);
			this.btnShifts.Name = "btnShifts";
			this.btnShifts.Size = new System.Drawing.Size(238, 70);
			this.btnShifts.TabIndex = 2;
			this.btnShifts.Text = "Shifts";
			this.btnShifts.UseVisualStyleBackColor = false;
			this.btnShifts.Click += new System.EventHandler(this.btnShifts_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label1.Location = new System.Drawing.Point(704, 196);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(94, 30);
			this.label1.TabIndex = 14;
			this.label1.Text = "Name:";
			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.Firebrick;
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.Font = new System.Drawing.Font("Century Gothic", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.button1.ForeColor = System.Drawing.Color.White;
			this.button1.Location = new System.Drawing.Point(804, 380);
			this.button1.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(209, 59);
			this.button1.TabIndex = 15;
			this.button1.Text = "Remove selected department";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Century Gothic", 19.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label2.Location = new System.Drawing.Point(762, 20);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(251, 32);
			this.label2.TabIndex = 16;
			this.label2.Text = "Departments Page";
			// 
			// AdminDepartmentsForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1584, 861);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.btnAddDepartment);
			this.Controls.Add(this.tbDepartmentName);
			this.Controls.Add(this.lbDepartments);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "AdminDepartmentsForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Departments";
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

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
		private Label label1;
		private Button button1;
		private Label label2;
	}
}