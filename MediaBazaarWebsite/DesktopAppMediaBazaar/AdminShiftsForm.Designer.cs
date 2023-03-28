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
			panel1 = new Panel();
			btnEmployees = new Button();
			btnShifts = new Button();
			label1 = new Label();
			panel1.SuspendLayout();
			SuspendLayout();
			// 
			// lbxShifts
			// 
			lbxShifts.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			lbxShifts.FormattingEnabled = true;
			lbxShifts.ItemHeight = 21;
			lbxShifts.Location = new Point(265, 114);
			lbxShifts.Margin = new Padding(2, 1, 2, 1);
			lbxShifts.Name = "lbxShifts";
			lbxShifts.Size = new Size(475, 466);
			lbxShifts.TabIndex = 0;
			// 
			// btnAdd
			// 
			btnAdd.BackColor = Color.FromArgb(64, 64, 64);
			btnAdd.FlatStyle = FlatStyle.Flat;
			btnAdd.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnAdd.ForeColor = Color.White;
			btnAdd.Location = new Point(769, 114);
			btnAdd.Margin = new Padding(2, 1, 2, 1);
			btnAdd.Name = "btnAdd";
			btnAdd.Size = new Size(307, 88);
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
			btnDelete.Location = new Point(769, 231);
			btnDelete.Margin = new Padding(2, 1, 2, 1);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(307, 87);
			btnDelete.TabIndex = 3;
			btnDelete.Text = "Delete the selected shift";
			btnDelete.UseVisualStyleBackColor = false;
			btnDelete.Click += btnDelete_Click;
			// 
			// panel1
			// 
			panel1.BackColor = Color.FromArgb(64, 64, 64);
			panel1.Controls.Add(btnEmployees);
			panel1.Controls.Add(btnShifts);
			panel1.Location = new Point(0, 0);
			panel1.Margin = new Padding(2, 1, 2, 1);
			panel1.Name = "panel1";
			panel1.Size = new Size(221, 642);
			panel1.TabIndex = 9;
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
			btnEmployees.Click += btnEmployees_Click_1;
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
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
			label1.Location = new Point(508, 24);
			label1.Margin = new Padding(2, 0, 2, 0);
			label1.Name = "label1";
			label1.Size = new Size(149, 32);
			label1.TabIndex = 3;
			label1.Text = "Shifts Page";
			// 
			// AdminShiftsForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1345, 644);
			Controls.Add(label1);
			Controls.Add(panel1);
			Controls.Add(btnDelete);
			Controls.Add(btnAdd);
			Controls.Add(lbxShifts);
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Margin = new Padding(2, 1, 2, 1);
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
		private Panel panel1;
		private Button btnEmployees;
		private Button btnShifts;
		private Label label1;
	}
}