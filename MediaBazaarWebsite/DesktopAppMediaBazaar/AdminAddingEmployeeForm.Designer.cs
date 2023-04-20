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
            label9 = new Label();
            comboBoxDepartment = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)numUpDownSalary).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(377, 22);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(332, 32);
            label1.TabIndex = 0;
            label1.Text = "Adding a new Employee";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(377, 69);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(68, 21);
            label2.TabIndex = 1;
            label2.Text = "Name*:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(377, 116);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(98, 21);
            label3.TabIndex = 2;
            label3.Text = "Username*:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(377, 166);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(92, 21);
            label4.TabIndex = 3;
            label4.Text = "Password*:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(377, 410);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(130, 21);
            label5.TabIndex = 4;
            label5.Text = "Available shift*:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(377, 317);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(66, 21);
            label6.TabIndex = 5;
            label6.Text = "Salary*:";
            // 
            // tbxName
            // 
            tbxName.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            tbxName.Location = new Point(497, 69);
            tbxName.Margin = new Padding(2, 1, 2, 1);
            tbxName.Name = "tbxName";
            tbxName.Size = new Size(213, 27);
            tbxName.TabIndex = 6;
            // 
            // tbxUsername
            // 
            tbxUsername.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            tbxUsername.Location = new Point(498, 116);
            tbxUsername.Margin = new Padding(2, 1, 2, 1);
            tbxUsername.Name = "tbxUsername";
            tbxUsername.Size = new Size(212, 27);
            tbxUsername.TabIndex = 7;
            // 
            // tbxPassword
            // 
            tbxPassword.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            tbxPassword.Location = new Point(498, 166);
            tbxPassword.Margin = new Padding(2, 1, 2, 1);
            tbxPassword.Name = "tbxPassword";
            tbxPassword.Size = new Size(212, 27);
            tbxPassword.TabIndex = 8;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.MediumSeaGreen;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Century Gothic", 15F, FontStyle.Regular, GraphicsUnit.Point);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(602, 543);
            btnCreate.Margin = new Padding(2, 1, 2, 1);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(200, 59);
            btnCreate.TabIndex = 11;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // cklMorning
            // 
            cklMorning.AutoSize = true;
            cklMorning.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cklMorning.Location = new Point(544, 411);
            cklMorning.Margin = new Padding(2, 1, 2, 1);
            cklMorning.Name = "cklMorning";
            cklMorning.Size = new Size(93, 25);
            cklMorning.TabIndex = 12;
            cklMorning.Text = "Morning";
            cklMorning.UseVisualStyleBackColor = true;
            // 
            // cklAfternoon
            // 
            cklAfternoon.AutoSize = true;
            cklAfternoon.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cklAfternoon.Location = new Point(544, 439);
            cklAfternoon.Margin = new Padding(2, 1, 2, 1);
            cklAfternoon.Name = "cklAfternoon";
            cklAfternoon.Size = new Size(109, 25);
            cklAfternoon.TabIndex = 13;
            cklAfternoon.Text = "Afternoon";
            cklAfternoon.UseVisualStyleBackColor = true;
            // 
            // cklEvening
            // 
            cklEvening.AutoSize = true;
            cklEvening.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cklEvening.Location = new Point(544, 468);
            cklEvening.Margin = new Padding(2, 1, 2, 1);
            cklEvening.Name = "cklEvening";
            cklEvening.Size = new Size(92, 25);
            cklEvening.TabIndex = 14;
            cklEvening.Text = "Evening";
            cklEvening.UseVisualStyleBackColor = true;
            // 
            // numUpDownSalary
            // 
            numUpDownSalary.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            numUpDownSalary.Location = new Point(497, 315);
            numUpDownSalary.Margin = new Padding(3, 2, 3, 2);
            numUpDownSalary.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numUpDownSalary.Name = "numUpDownSalary";
            numUpDownSalary.Size = new Size(213, 27);
            numUpDownSalary.TabIndex = 15;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Brown;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Century Gothic", 15F, FontStyle.Regular, GraphicsUnit.Point);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(345, 543);
            btnBack.Margin = new Padding(2, 1, 2, 1);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(200, 59);
            btnBack.TabIndex = 16;
            btnBack.Text = "Go back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(377, 218);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(55, 21);
            label7.TabIndex = 17;
            label7.Text = "Email:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(377, 270);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(63, 21);
            label8.TabIndex = 18;
            label8.Text = "Phone:";
            // 
            // tbxEmail
            // 
            tbxEmail.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            tbxEmail.Location = new Point(497, 215);
            tbxEmail.Margin = new Padding(2, 1, 2, 1);
            tbxEmail.Name = "tbxEmail";
            tbxEmail.Size = new Size(213, 27);
            tbxEmail.TabIndex = 19;
            // 
            // tbxPhone
            // 
            tbxPhone.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            tbxPhone.Location = new Point(498, 267);
            tbxPhone.Margin = new Padding(2, 1, 2, 1);
            tbxPhone.Name = "tbxPhone";
            tbxPhone.Size = new Size(212, 27);
            tbxPhone.TabIndex = 20;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(377, 366);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(112, 21);
            label9.TabIndex = 21;
            label9.Text = "Department:";
            // 
            // comboBoxDepartment
            // 
            comboBoxDepartment.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            comboBoxDepartment.FormattingEnabled = true;
            comboBoxDepartment.Location = new Point(497, 365);
            comboBoxDepartment.Margin = new Padding(2, 1, 2, 1);
            comboBoxDepartment.Name = "comboBoxDepartment";
            comboBoxDepartment.Size = new Size(215, 29);
            comboBoxDepartment.TabIndex = 22;
            comboBoxDepartment.SelectedIndexChanged += comboBoxDepartment_SelectedIndexChanged;
            // 
            // AdminAddingEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1097, 647);
            Controls.Add(comboBoxDepartment);
            Controls.Add(label9);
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
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(2, 1, 2, 1);
            Name = "AdminAddingEmployeeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddingEmployeeForm";
            FormClosing += AdminAddingEmployeeForm_FormClosing;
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
        private Label label9;
        private ComboBox comboBoxDepartment;
    }
}