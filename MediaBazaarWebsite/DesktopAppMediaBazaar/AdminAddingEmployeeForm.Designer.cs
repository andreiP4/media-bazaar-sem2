namespace DesktopAppMediaBazaar
{
	partial class AdminAddingEmployeeForm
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
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			label5 = new Label();
			label6 = new Label();
			tbxName = new TextBox();
			tbxUsername = new TextBox();
			tbxPassword = new TextBox();
			btnCreate = new Button();
			cklMorning = new CheckBox();
			cklAfternoon = new CheckBox();
			cklEvening = new CheckBox();
			numUpDownSalary = new NumericUpDown();
			btnBack = new Button();
			label7 = new Label();
			label8 = new Label();
			tbxEmail = new TextBox();
			tbxPhone = new TextBox();
			((System.ComponentModel.ISupportInitialize)numUpDownSalary).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
			label1.Location = new Point(772, 82);
			label1.Name = "label1";
			label1.Size = new Size(642, 62);
			label1.TabIndex = 0;
			label1.Text = "Adding a new Employee";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			label2.Location = new Point(691, 245);
			label2.Name = "label2";
			label2.Size = new Size(136, 39);
			label2.TabIndex = 1;
			label2.Text = "Name*:";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			label3.Location = new Point(691, 346);
			label3.Name = "label3";
			label3.Size = new Size(196, 39);
			label3.TabIndex = 2;
			label3.Text = "Username*:";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			label4.Location = new Point(691, 452);
			label4.Name = "label4";
			label4.Size = new Size(185, 39);
			label4.TabIndex = 3;
			label4.Text = "Password*:";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			label5.Location = new Point(691, 933);
			label5.Name = "label5";
			label5.Size = new Size(251, 39);
			label5.TabIndex = 4;
			label5.Text = "Available time:";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			label6.Location = new Point(691, 806);
			label6.Name = "label6";
			label6.Size = new Size(119, 39);
			label6.TabIndex = 5;
			label6.Text = "Salary:";
			// 
			// tbxName
			// 
			tbxName.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			tbxName.Location = new Point(876, 242);
			tbxName.Name = "tbxName";
			tbxName.Size = new Size(341, 47);
			tbxName.TabIndex = 6;
			// 
			// tbxUsername
			// 
			tbxUsername.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			tbxUsername.Location = new Point(946, 343);
			tbxUsername.Name = "tbxUsername";
			tbxUsername.Size = new Size(390, 47);
			tbxUsername.TabIndex = 7;
			// 
			// tbxPassword
			// 
			tbxPassword.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			tbxPassword.Location = new Point(933, 452);
			tbxPassword.Name = "tbxPassword";
			tbxPassword.Size = new Size(374, 47);
			tbxPassword.TabIndex = 8;
			// 
			// btnCreate
			// 
			btnCreate.BackColor = Color.MediumSeaGreen;
			btnCreate.FlatStyle = FlatStyle.Flat;
			btnCreate.Font = new Font("Century Gothic", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnCreate.ForeColor = Color.White;
			btnCreate.Location = new Point(1113, 1170);
			btnCreate.Name = "btnCreate";
			btnCreate.Size = new Size(371, 125);
			btnCreate.TabIndex = 11;
			btnCreate.Text = "Create";
			btnCreate.UseVisualStyleBackColor = false;
			btnCreate.Click += btnCreate_Click;
			// 
			// cklMorning
			// 
			cklMorning.AutoSize = true;
			cklMorning.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			cklMorning.Location = new Point(1001, 934);
			cklMorning.Name = "cklMorning";
			cklMorning.Size = new Size(178, 43);
			cklMorning.TabIndex = 12;
			cklMorning.Text = "Morning";
			cklMorning.UseVisualStyleBackColor = true;
			// 
			// cklAfternoon
			// 
			cklAfternoon.AutoSize = true;
			cklAfternoon.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			cklAfternoon.Location = new Point(1001, 1000);
			cklAfternoon.Name = "cklAfternoon";
			cklAfternoon.Size = new Size(205, 43);
			cklAfternoon.TabIndex = 13;
			cklAfternoon.Text = "Afternoon";
			cklAfternoon.UseVisualStyleBackColor = true;
			// 
			// cklEvening
			// 
			cklEvening.AutoSize = true;
			cklEvening.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			cklEvening.Location = new Point(1001, 1062);
			cklEvening.Name = "cklEvening";
			cklEvening.Size = new Size(175, 43);
			cklEvening.TabIndex = 14;
			cklEvening.Text = "Evening";
			cklEvening.UseVisualStyleBackColor = true;
			// 
			// numUpDownSalary
			// 
			numUpDownSalary.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			numUpDownSalary.Location = new Point(876, 804);
			numUpDownSalary.Margin = new Padding(5);
			numUpDownSalary.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
			numUpDownSalary.Name = "numUpDownSalary";
			numUpDownSalary.Size = new Size(308, 47);
			numUpDownSalary.TabIndex = 15;
			// 
			// btnBack
			// 
			btnBack.BackColor = Color.Brown;
			btnBack.FlatStyle = FlatStyle.Flat;
			btnBack.Font = new Font("Century Gothic", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnBack.ForeColor = Color.White;
			btnBack.Location = new Point(636, 1170);
			btnBack.Name = "btnBack";
			btnBack.Size = new Size(371, 125);
			btnBack.TabIndex = 16;
			btnBack.Text = "Go back";
			btnBack.UseVisualStyleBackColor = false;
			btnBack.Click += btnBack_Click;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			label7.Location = new Point(691, 563);
			label7.Name = "label7";
			label7.Size = new Size(108, 39);
			label7.TabIndex = 17;
			label7.Text = "Email:";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			label8.Location = new Point(691, 675);
			label8.Name = "label8";
			label8.Size = new Size(127, 39);
			label8.TabIndex = 18;
			label8.Text = "Phone:";
			// 
			// tbxEmail
			// 
			tbxEmail.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			tbxEmail.Location = new Point(855, 560);
			tbxEmail.Name = "tbxEmail";
			tbxEmail.Size = new Size(402, 47);
			tbxEmail.TabIndex = 19;
			// 
			// tbxPhone
			// 
			tbxPhone.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			tbxPhone.Location = new Point(864, 672);
			tbxPhone.Name = "tbxPhone";
			tbxPhone.Size = new Size(353, 47);
			tbxPhone.TabIndex = 20;
			// 
			// AdminAddingEmployeeForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2178, 1360);
			Controls.Add(tbxPhone);
			Controls.Add(tbxEmail);
			Controls.Add(label8);
			Controls.Add(label7);
			Controls.Add(btnBack);
			Controls.Add(numUpDownSalary);
			Controls.Add(cklEvening);
			Controls.Add(cklAfternoon);
			Controls.Add(cklMorning);
			Controls.Add(btnCreate);
			Controls.Add(tbxPassword);
			Controls.Add(tbxUsername);
			Controls.Add(tbxName);
			Controls.Add(label6);
			Controls.Add(label5);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "AdminAddingEmployeeForm";
			Text = "AddingEmployeeForm";
			WindowState = FormWindowState.Maximized;
			((System.ComponentModel.ISupportInitialize)numUpDownSalary).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private Label label4;
		private Label label5;
		private Label label6;
		private TextBox tbxName;
		private TextBox tbxUsername;
		private TextBox tbxPassword;
		private Button btnCreate;
		private CheckBox cklMorning;
		private CheckBox cklAfternoon;
		private CheckBox cklEvening;
		private NumericUpDown numUpDownSalary;
		private Button btnBack;
		private Label label7;
		private Label label8;
		private TextBox tbxEmail;
		private TextBox tbxPhone;
	}
}