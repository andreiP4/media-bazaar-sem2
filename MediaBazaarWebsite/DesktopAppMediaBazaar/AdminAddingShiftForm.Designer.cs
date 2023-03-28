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
			label1 = new Label();
			cmbEmployees = new ComboBox();
			label2 = new Label();
			label3 = new Label();
			clbShiftTypes = new CheckedListBox();
			btnBack = new Button();
			btnAdd = new Button();
			dateTimePicker = new DateTimePicker();
			label4 = new Label();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Century Gothic", 19F, FontStyle.Regular, GraphicsUnit.Point);
			label1.Location = new Point(567, 48);
			label1.Margin = new Padding(2, 0, 2, 0);
			label1.Name = "label1";
			label1.Size = new Size(216, 32);
			label1.TabIndex = 0;
			label1.Text = "Add a new Shift";
			// 
			// cmbEmployees
			// 
			cmbEmployees.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbEmployees.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			cmbEmployees.FormattingEnabled = true;
			cmbEmployees.Location = new Point(625, 191);
			cmbEmployees.Margin = new Padding(2, 1, 2, 1);
			cmbEmployees.Name = "cmbEmployees";
			cmbEmployees.Size = new Size(260, 29);
			cmbEmployees.TabIndex = 1;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			label2.Location = new Point(456, 191);
			label2.Margin = new Padding(2, 0, 2, 0);
			label2.Name = "label2";
			label2.Size = new Size(96, 21);
			label2.TabIndex = 2;
			label2.Text = "Employee*:";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			label3.Location = new Point(456, 330);
			label3.Margin = new Padding(2, 0, 2, 0);
			label3.Name = "label3";
			label3.Size = new Size(93, 21);
			label3.TabIndex = 3;
			label3.Text = "Shift type*:";
			// 
			// clbShiftTypes
			// 
			clbShiftTypes.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			clbShiftTypes.FormattingEnabled = true;
			clbShiftTypes.Items.AddRange(new object[] { "Morning (9am - 12pm)", "Afternoon (1pm - 4pm)", "Evening (5pm - 9pm)" });
			clbShiftTypes.Location = new Point(625, 330);
			clbShiftTypes.Margin = new Padding(2, 1, 2, 1);
			clbShiftTypes.Name = "clbShiftTypes";
			clbShiftTypes.Size = new Size(260, 70);
			clbShiftTypes.TabIndex = 5;
			// 
			// btnBack
			// 
			btnBack.BackColor = Color.Brown;
			btnBack.FlatStyle = FlatStyle.Flat;
			btnBack.Font = new Font("Century Gothic", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnBack.ForeColor = Color.White;
			btnBack.Location = new Point(456, 451);
			btnBack.Margin = new Padding(2, 1, 2, 1);
			btnBack.Name = "btnBack";
			btnBack.Size = new Size(231, 54);
			btnBack.TabIndex = 6;
			btnBack.Text = "Back";
			btnBack.UseVisualStyleBackColor = false;
			btnBack.Click += btnBack_Click;
			// 
			// btnAdd
			// 
			btnAdd.BackColor = Color.MediumSeaGreen;
			btnAdd.FlatStyle = FlatStyle.Flat;
			btnAdd.Font = new Font("Century Gothic", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnAdd.ForeColor = Color.White;
			btnAdd.Location = new Point(724, 451);
			btnAdd.Margin = new Padding(2, 1, 2, 1);
			btnAdd.Name = "btnAdd";
			btnAdd.Size = new Size(220, 54);
			btnAdd.TabIndex = 7;
			btnAdd.Text = "Add a shift";
			btnAdd.UseVisualStyleBackColor = false;
			btnAdd.Click += btnAdd_Click;
			// 
			// dateTimePicker
			// 
			dateTimePicker.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			dateTimePicker.Location = new Point(625, 260);
			dateTimePicker.Margin = new Padding(2, 1, 2, 1);
			dateTimePicker.Name = "dateTimePicker";
			dateTimePicker.Size = new Size(260, 27);
			dateTimePicker.TabIndex = 8;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			label4.Location = new Point(456, 263);
			label4.Margin = new Padding(2, 0, 2, 0);
			label4.Name = "label4";
			label4.Size = new Size(136, 21);
			label4.TabIndex = 9;
			label4.Text = "Day of the shift*:";
			// 
			// AdminAddingShiftForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1345, 644);
			Controls.Add(label4);
			Controls.Add(dateTimePicker);
			Controls.Add(btnAdd);
			Controls.Add(btnBack);
			Controls.Add(clbShiftTypes);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(cmbEmployees);
			Controls.Add(label1);
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Margin = new Padding(2, 1, 2, 1);
			Name = "AdminAddingShiftForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "AdminAddShiftForm";
			FormClosing += AdminAddingShiftForm_FormClosing;
			ResumeLayout(false);
			PerformLayout();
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