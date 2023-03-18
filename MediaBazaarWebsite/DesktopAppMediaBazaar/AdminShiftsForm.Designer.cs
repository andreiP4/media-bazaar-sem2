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
			this.lbxShifts = new System.Windows.Forms.ListBox();
			this.btnAdd = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.btnEmployees = new System.Windows.Forms.Button();
			this.btnShifts = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// lbxShifts
			// 
			this.lbxShifts.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.lbxShifts.FormattingEnabled = true;
			this.lbxShifts.ItemHeight = 21;
			this.lbxShifts.Location = new System.Drawing.Point(265, 114);
			this.lbxShifts.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.lbxShifts.Name = "lbxShifts";
			this.lbxShifts.Size = new System.Drawing.Size(475, 466);
			this.lbxShifts.TabIndex = 0;
			// 
			// btnAdd
			// 
			this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAdd.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.btnAdd.ForeColor = System.Drawing.Color.White;
			this.btnAdd.Location = new System.Drawing.Point(769, 114);
			this.btnAdd.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(307, 88);
			this.btnAdd.TabIndex = 1;
			this.btnAdd.Text = "Add a new Shift";
			this.btnAdd.UseVisualStyleBackColor = false;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// btnDelete
			// 
			this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDelete.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.btnDelete.ForeColor = System.Drawing.Color.White;
			this.btnDelete.Location = new System.Drawing.Point(769, 231);
			this.btnDelete.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(307, 87);
			this.btnDelete.TabIndex = 3;
			this.btnDelete.Text = "Delete the selected shift";
			this.btnDelete.UseVisualStyleBackColor = false;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.panel1.Controls.Add(this.btnEmployees);
			this.panel1.Controls.Add(this.btnShifts);
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(221, 642);
			this.panel1.TabIndex = 9;
			// 
			// btnEmployees
			// 
			this.btnEmployees.BackColor = System.Drawing.Color.Teal;
			this.btnEmployees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnEmployees.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.btnEmployees.ForeColor = System.Drawing.Color.White;
			this.btnEmployees.Location = new System.Drawing.Point(-3, 137);
			this.btnEmployees.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.btnEmployees.Name = "btnEmployees";
			this.btnEmployees.Size = new System.Drawing.Size(224, 72);
			this.btnEmployees.TabIndex = 1;
			this.btnEmployees.Text = "Employees";
			this.btnEmployees.UseVisualStyleBackColor = false;
			this.btnEmployees.Click += new System.EventHandler(this.btnEmployees_Click_1);
			// 
			// btnShifts
			// 
			this.btnShifts.BackColor = System.Drawing.Color.MediumSeaGreen;
			this.btnShifts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnShifts.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.btnShifts.ForeColor = System.Drawing.Color.White;
			this.btnShifts.Location = new System.Drawing.Point(-5, 231);
			this.btnShifts.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.btnShifts.Name = "btnShifts";
			this.btnShifts.Size = new System.Drawing.Size(226, 75);
			this.btnShifts.TabIndex = 2;
			this.btnShifts.Text = "Shifts";
			this.btnShifts.UseVisualStyleBackColor = false;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Century Gothic", 19.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label1.Location = new System.Drawing.Point(508, 24);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(149, 32);
			this.label1.TabIndex = 3;
			this.label1.Text = "Shifts Page";
			// 
			// AdminShiftsForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1287, 680);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.lbxShifts);
			this.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.Name = "AdminShiftsForm";
			this.Text = "AdminShiftsForm";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AdminShiftsForm_FormClosing);
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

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