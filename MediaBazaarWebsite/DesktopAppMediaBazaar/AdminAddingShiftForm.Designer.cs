namespace DesktopAppMediaBazaar
{
	partial class AdminAddingShiftForm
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
			this.label1 = new System.Windows.Forms.Label();
			this.cmbEmployees = new System.Windows.Forms.ComboBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.clbShiftTypes = new System.Windows.Forms.CheckedListBox();
			this.btnBack = new System.Windows.Forms.Button();
			this.btnAdd = new System.Windows.Forms.Button();
			this.dateTimePicker = new System.Windows.Forms.DateTimePicker();
			this.label4 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Century Gothic", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label1.Location = new System.Drawing.Point(475, 32);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(216, 32);
			this.label1.TabIndex = 0;
			this.label1.Text = "Add a new Shift";
			// 
			// cmbEmployees
			// 
			this.cmbEmployees.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbEmployees.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.cmbEmployees.FormattingEnabled = true;
			this.cmbEmployees.Location = new System.Drawing.Point(571, 114);
			this.cmbEmployees.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.cmbEmployees.Name = "cmbEmployees";
			this.cmbEmployees.Size = new System.Drawing.Size(219, 29);
			this.cmbEmployees.TabIndex = 1;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label2.Location = new System.Drawing.Point(423, 115);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(96, 21);
			this.label2.TabIndex = 2;
			this.label2.Text = "Employee*:";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label3.Location = new System.Drawing.Point(423, 254);
			this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(93, 21);
			this.label3.TabIndex = 3;
			this.label3.Text = "Shift type*:";
			// 
			// clbShiftTypes
			// 
			this.clbShiftTypes.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.clbShiftTypes.FormattingEnabled = true;
			this.clbShiftTypes.Items.AddRange(new object[] {
            "Morning (9am - 12pm)",
            "Afternoon (1pm - 4pm)",
            "Evening (5pm - 9pm)"});
			this.clbShiftTypes.Location = new System.Drawing.Point(546, 254);
			this.clbShiftTypes.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.clbShiftTypes.Name = "clbShiftTypes";
			this.clbShiftTypes.Size = new System.Drawing.Size(264, 70);
			this.clbShiftTypes.TabIndex = 5;
			// 
			// btnBack
			// 
			this.btnBack.BackColor = System.Drawing.Color.Brown;
			this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnBack.Font = new System.Drawing.Font("Century Gothic", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.btnBack.ForeColor = System.Drawing.Color.White;
			this.btnBack.Location = new System.Drawing.Point(423, 375);
			this.btnBack.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.btnBack.Name = "btnBack";
			this.btnBack.Size = new System.Drawing.Size(231, 54);
			this.btnBack.TabIndex = 6;
			this.btnBack.Text = "Back";
			this.btnBack.UseVisualStyleBackColor = false;
			this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
			// 
			// btnAdd
			// 
			this.btnAdd.BackColor = System.Drawing.Color.MediumSeaGreen;
			this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAdd.Font = new System.Drawing.Font("Century Gothic", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.btnAdd.ForeColor = System.Drawing.Color.White;
			this.btnAdd.Location = new System.Drawing.Point(691, 375);
			this.btnAdd.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(220, 54);
			this.btnAdd.TabIndex = 7;
			this.btnAdd.Text = "Add a shift";
			this.btnAdd.UseVisualStyleBackColor = false;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// dateTimePicker
			// 
			this.dateTimePicker.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.dateTimePicker.Location = new System.Drawing.Point(592, 184);
			this.dateTimePicker.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.dateTimePicker.Name = "dateTimePicker";
			this.dateTimePicker.Size = new System.Drawing.Size(260, 27);
			this.dateTimePicker.TabIndex = 8;
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label4.Location = new System.Drawing.Point(423, 187);
			this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(136, 21);
			this.label4.TabIndex = 9;
			this.label4.Text = "Day of the shift*:";
			// 
			// AdminAddingShiftForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1036, 497);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.dateTimePicker);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.btnBack);
			this.Controls.Add(this.clbShiftTypes);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.cmbEmployees);
			this.Controls.Add(this.label1);
			this.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.Name = "AdminAddingShiftForm";
			this.Text = "AdminAddShiftForm";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AdminAddingShiftForm_FormClosing);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private Label label1;
		private ComboBox cmbEmployees;
		private Label label2;
		private Label label3;
		private CheckedListBox clbShiftTypes;
		private Button btnBack;
		private Button btnAdd;
		private DateTimePicker dateTimePicker;
		private Label label4;
	}
}