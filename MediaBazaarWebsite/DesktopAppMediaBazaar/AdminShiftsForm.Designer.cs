namespace DesktopAppMediaBazaar
{
	partial class AdminShiftsForm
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
			lbxShifts = new ListBox();
			btnAdd = new Button();
			btnDelete = new Button();
			label1 = new Label();
			panel1 = new Panel();
			btnLogout = new Button();
			btnDepartments = new Button();
			btnEmployees = new Button();
			btnShifts = new Button();
			btnCancelledShifts = new Button();
			panel1.SuspendLayout();
			SuspendLayout();
			// 
			// lbxShifts
			// 
			lbxShifts.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			lbxShifts.FormattingEnabled = true;
			lbxShifts.ItemHeight = 39;
			lbxShifts.Location = new Point(492, 243);
			lbxShifts.Margin = new Padding(4, 2, 4, 2);
			lbxShifts.Name = "lbxShifts";
			lbxShifts.Size = new Size(879, 979);
			lbxShifts.TabIndex = 0;
			// 
			// btnAdd
			// 
			btnAdd.BackColor = Color.FromArgb(64, 64, 64);
			btnAdd.FlatStyle = FlatStyle.Flat;
			btnAdd.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnAdd.ForeColor = Color.White;
			btnAdd.Location = new Point(1428, 243);
			btnAdd.Margin = new Padding(4, 2, 4, 2);
			btnAdd.Name = "btnAdd";
			btnAdd.Size = new Size(570, 188);
			btnAdd.TabIndex = 1;
			btnAdd.Text = "Add a new Shift";
			btnAdd.UseVisualStyleBackColor = false;
			btnAdd.Click += btnAdd_Click;
			// 
			// btnDelete
			// 
			btnDelete.BackColor = Color.FromArgb(64, 64, 64);
			btnDelete.FlatStyle = FlatStyle.Flat;
			btnDelete.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnDelete.ForeColor = Color.White;
			btnDelete.Location = new Point(1428, 493);
			btnDelete.Margin = new Padding(4, 2, 4, 2);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(570, 186);
			btnDelete.TabIndex = 3;
			btnDelete.Text = "Delete the selected shift";
			btnDelete.UseVisualStyleBackColor = false;
			btnDelete.Click += btnDelete_Click;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
			label1.Location = new Point(943, 51);
			label1.Margin = new Padding(4, 0, 4, 0);
			label1.Name = "label1";
			label1.Size = new Size(293, 62);
			label1.TabIndex = 3;
			label1.Text = "Shifts Page";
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
			panel1.TabIndex = 5;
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
			btnCancelledShifts.Location = new Point(-5, 912);
			btnCancelledShifts.Margin = new Padding(6);
			btnCancelledShifts.Name = "btnCancelledShifts";
			btnCancelledShifts.Size = new Size(416, 160);
			btnCancelledShifts.TabIndex = 15;
			btnCancelledShifts.Text = "Cancelled shifts";
			btnCancelledShifts.UseVisualStyleBackColor = false;
			btnCancelledShifts.Click += btnCancelledShifts_Click;
			// 
			// AdminShiftsForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2498, 1374);
			Controls.Add(panel1);
			Controls.Add(label1);
			Controls.Add(btnDelete);
			Controls.Add(btnAdd);
			Controls.Add(lbxShifts);
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Margin = new Padding(4, 2, 4, 2);
			Name = "AdminShiftsForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "AdminShiftsForm";
			FormClosing += AdminShiftsForm_FormClosing;
			panel1.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private ListBox lbxShifts;
		private Button btnAdd;
		private Button btnDelete;
		private Label label1;
		private Panel panel1;
		private Button btnLogout;
		private Button btnDepartments;
		private Button btnEmployees;
		private Button btnShifts;
		private Button btnCancelledShifts;
	}
}