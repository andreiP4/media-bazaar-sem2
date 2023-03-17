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
			btnViewDetails = new Button();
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
			lbxShifts.ItemHeight = 39;
			lbxShifts.Location = new Point(492, 244);
			lbxShifts.Name = "lbxShifts";
			lbxShifts.Size = new Size(879, 1018);
			lbxShifts.TabIndex = 0;
			// 
			// btnAdd
			// 
			btnAdd.BackColor = Color.FromArgb(64, 64, 64);
			btnAdd.FlatStyle = FlatStyle.Flat;
			btnAdd.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnAdd.ForeColor = Color.White;
			btnAdd.Location = new Point(1415, 563);
			btnAdd.Name = "btnAdd";
			btnAdd.Size = new Size(571, 187);
			btnAdd.TabIndex = 1;
			btnAdd.Text = "Add a new Shift";
			btnAdd.UseVisualStyleBackColor = false;
			btnAdd.Click += btnAdd_Click;
			// 
			// btnViewDetails
			// 
			btnViewDetails.BackColor = Color.FromArgb(64, 64, 64);
			btnViewDetails.FlatStyle = FlatStyle.Flat;
			btnViewDetails.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnViewDetails.ForeColor = Color.White;
			btnViewDetails.Location = new Point(1415, 323);
			btnViewDetails.Name = "btnViewDetails";
			btnViewDetails.Size = new Size(571, 178);
			btnViewDetails.TabIndex = 2;
			btnViewDetails.Text = "View details fo the selected shift";
			btnViewDetails.UseVisualStyleBackColor = false;
			// 
			// btnDelete
			// 
			btnDelete.BackColor = Color.FromArgb(64, 64, 64);
			btnDelete.FlatStyle = FlatStyle.Flat;
			btnDelete.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnDelete.ForeColor = Color.White;
			btnDelete.Location = new Point(1415, 812);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(571, 185);
			btnDelete.TabIndex = 3;
			btnDelete.Text = "Delete the selected shift";
			btnDelete.UseVisualStyleBackColor = false;
			// 
			// panel1
			// 
			panel1.BackColor = Color.FromArgb(64, 64, 64);
			panel1.Controls.Add(btnEmployees);
			panel1.Controls.Add(btnShifts);
			panel1.Location = new Point(0, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(411, 1370);
			panel1.TabIndex = 9;
			// 
			// btnEmployees
			// 
			btnEmployees.BackColor = Color.Teal;
			btnEmployees.FlatStyle = FlatStyle.Flat;
			btnEmployees.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			btnEmployees.ForeColor = Color.White;
			btnEmployees.Location = new Point(-5, 293);
			btnEmployees.Name = "btnEmployees";
			btnEmployees.Size = new Size(416, 153);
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
			btnShifts.Location = new Point(-9, 493);
			btnShifts.Name = "btnShifts";
			btnShifts.Size = new Size(420, 159);
			btnShifts.TabIndex = 2;
			btnShifts.Text = "Shifts";
			btnShifts.UseVisualStyleBackColor = false;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
			label1.Location = new Point(943, 51);
			label1.Name = "label1";
			label1.Size = new Size(293, 62);
			label1.TabIndex = 3;
			label1.Text = "Shifts Page";
			// 
			// AdminShiftsForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2178, 1360);
			Controls.Add(label1);
			Controls.Add(panel1);
			Controls.Add(btnDelete);
			Controls.Add(btnViewDetails);
			Controls.Add(btnAdd);
			Controls.Add(lbxShifts);
			Name = "AdminShiftsForm";
			Text = "AdminShiftsForm";
			WindowState = FormWindowState.Maximized;
			panel1.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private ListBox lbxShifts;
		private Button btnAdd;
		private Button btnViewDetails;
		private Button btnDelete;
		private Panel panel1;
		private Button btnEmployees;
		private Button btnShifts;
		private Label label1;
	}
}