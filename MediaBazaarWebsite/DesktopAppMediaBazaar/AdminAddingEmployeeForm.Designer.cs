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
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.tbxName = new System.Windows.Forms.TextBox();
			this.tbxUsername = new System.Windows.Forms.TextBox();
			this.tbxPassword = new System.Windows.Forms.TextBox();
			this.btnCreate = new System.Windows.Forms.Button();
			this.cklMorning = new System.Windows.Forms.CheckBox();
			this.cklAfternoon = new System.Windows.Forms.CheckBox();
			this.cklEvening = new System.Windows.Forms.CheckBox();
			this.numUpDownSalary = new System.Windows.Forms.NumericUpDown();
			this.btnBack = new System.Windows.Forms.Button();
			this.label7 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.tbxEmail = new System.Windows.Forms.TextBox();
			this.tbxPhone = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.numUpDownSalary)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label1.Location = new System.Drawing.Point(94, 15);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(364, 45);
			this.label1.TabIndex = 0;
			this.label1.Text = "Adding a new Employee";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(47, 82);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(58, 20);
			this.label2.TabIndex = 1;
			this.label2.Text = "Name*:";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(47, 114);
			this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(84, 20);
			this.label3.TabIndex = 2;
			this.label3.Text = "Username*:";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(47, 149);
			this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(79, 20);
			this.label4.TabIndex = 3;
			this.label4.Text = "Password*:";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(47, 216);
			this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(108, 20);
			this.label5.TabIndex = 4;
			this.label5.Text = "Available time:";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(47, 182);
			this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(52, 20);
			this.label6.TabIndex = 5;
			this.label6.Text = "Salary:";
			// 
			// tbxName
			// 
			this.tbxName.Location = new System.Drawing.Point(108, 80);
			this.tbxName.Margin = new System.Windows.Forms.Padding(2);
			this.tbxName.Name = "tbxName";
			this.tbxName.Size = new System.Drawing.Size(125, 27);
			this.tbxName.TabIndex = 6;
			// 
			// tbxUsername
			// 
			this.tbxUsername.Location = new System.Drawing.Point(135, 112);
			this.tbxUsername.Margin = new System.Windows.Forms.Padding(2);
			this.tbxUsername.Name = "tbxUsername";
			this.tbxUsername.Size = new System.Drawing.Size(125, 27);
			this.tbxUsername.TabIndex = 7;
			// 
			// tbxPassword
			// 
			this.tbxPassword.Location = new System.Drawing.Point(129, 148);
			this.tbxPassword.Margin = new System.Windows.Forms.Padding(2);
			this.tbxPassword.Name = "tbxPassword";
			this.tbxPassword.Size = new System.Drawing.Size(125, 27);
			this.tbxPassword.TabIndex = 8;
			// 
			// btnCreate
			// 
			this.btnCreate.Location = new System.Drawing.Point(313, 314);
			this.btnCreate.Margin = new System.Windows.Forms.Padding(2);
			this.btnCreate.Name = "btnCreate";
			this.btnCreate.Size = new System.Drawing.Size(162, 44);
			this.btnCreate.TabIndex = 11;
			this.btnCreate.Text = "Create";
			this.btnCreate.UseVisualStyleBackColor = true;
			this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
			// 
			// cklMorning
			// 
			this.cklMorning.AutoSize = true;
			this.cklMorning.Location = new System.Drawing.Point(163, 216);
			this.cklMorning.Margin = new System.Windows.Forms.Padding(2);
			this.cklMorning.Name = "cklMorning";
			this.cklMorning.Size = new System.Drawing.Size(87, 24);
			this.cklMorning.TabIndex = 12;
			this.cklMorning.Text = "Morning";
			this.cklMorning.UseVisualStyleBackColor = true;
			// 
			// cklAfternoon
			// 
			this.cklAfternoon.AutoSize = true;
			this.cklAfternoon.Location = new System.Drawing.Point(163, 241);
			this.cklAfternoon.Margin = new System.Windows.Forms.Padding(2);
			this.cklAfternoon.Name = "cklAfternoon";
			this.cklAfternoon.Size = new System.Drawing.Size(98, 24);
			this.cklAfternoon.TabIndex = 13;
			this.cklAfternoon.Text = "Afternoon";
			this.cklAfternoon.UseVisualStyleBackColor = true;
			// 
			// cklEvening
			// 
			this.cklEvening.AutoSize = true;
			this.cklEvening.Location = new System.Drawing.Point(163, 268);
			this.cklEvening.Margin = new System.Windows.Forms.Padding(2);
			this.cklEvening.Name = "cklEvening";
			this.cklEvening.Size = new System.Drawing.Size(83, 24);
			this.cklEvening.TabIndex = 14;
			this.cklEvening.Text = "Evening";
			this.cklEvening.UseVisualStyleBackColor = true;
			// 
			// numUpDownSalary
			// 
			this.numUpDownSalary.Location = new System.Drawing.Point(108, 181);
			this.numUpDownSalary.Margin = new System.Windows.Forms.Padding(2);
			this.numUpDownSalary.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
			this.numUpDownSalary.Name = "numUpDownSalary";
			this.numUpDownSalary.Size = new System.Drawing.Size(148, 27);
			this.numUpDownSalary.TabIndex = 15;
			// 
			// btnBack
			// 
			this.btnBack.Location = new System.Drawing.Point(101, 314);
			this.btnBack.Margin = new System.Windows.Forms.Padding(2);
			this.btnBack.Name = "btnBack";
			this.btnBack.Size = new System.Drawing.Size(162, 44);
			this.btnBack.TabIndex = 16;
			this.btnBack.Text = "Go back";
			this.btnBack.UseVisualStyleBackColor = true;
			this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(315, 78);
			this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(49, 20);
			this.label7.TabIndex = 17;
			this.label7.Text = "Email:";
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Location = new System.Drawing.Point(315, 112);
			this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(53, 20);
			this.label8.TabIndex = 18;
			this.label8.Text = "Phone:";
			// 
			// tbxEmail
			// 
			this.tbxEmail.Location = new System.Drawing.Point(366, 76);
			this.tbxEmail.Margin = new System.Windows.Forms.Padding(2);
			this.tbxEmail.Name = "tbxEmail";
			this.tbxEmail.Size = new System.Drawing.Size(125, 27);
			this.tbxEmail.TabIndex = 19;
			// 
			// tbxPhone
			// 
			this.tbxPhone.Location = new System.Drawing.Point(372, 111);
			this.tbxPhone.Margin = new System.Windows.Forms.Padding(2);
			this.tbxPhone.Name = "tbxPhone";
			this.tbxPhone.Size = new System.Drawing.Size(125, 27);
			this.tbxPhone.TabIndex = 20;
			// 
			// AdminAddingEmployeeForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(571, 366);
			this.Controls.Add(this.tbxPhone);
			this.Controls.Add(this.tbxEmail);
			this.Controls.Add(this.label8);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.btnBack);
			this.Controls.Add(this.numUpDownSalary);
			this.Controls.Add(this.cklEvening);
			this.Controls.Add(this.cklAfternoon);
			this.Controls.Add(this.cklMorning);
			this.Controls.Add(this.btnCreate);
			this.Controls.Add(this.tbxPassword);
			this.Controls.Add(this.tbxUsername);
			this.Controls.Add(this.tbxName);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "AdminAddingEmployeeForm";
			this.Text = "AddingEmployeeForm";
			((System.ComponentModel.ISupportInitialize)(this.numUpDownSalary)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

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