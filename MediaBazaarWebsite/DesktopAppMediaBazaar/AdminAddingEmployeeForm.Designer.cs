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
            label1.Font = new Font("Segoe UI", 19F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(153, 24);
            label1.Name = "label1";
            label1.Size = new Size(575, 68);
            label1.TabIndex = 0;
            label1.Text = "Adding a new Employee";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(77, 131);
            label2.Name = "label2";
            label2.Size = new Size(93, 32);
            label2.TabIndex = 1;
            label2.Text = "Name*:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(77, 183);
            label3.Name = "label3";
            label3.Size = new Size(136, 32);
            label3.TabIndex = 2;
            label3.Text = "Username*:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(77, 239);
            label4.Name = "label4";
            label4.Size = new Size(126, 32);
            label4.TabIndex = 3;
            label4.Text = "Password*:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(77, 346);
            label5.Name = "label5";
            label5.Size = new Size(170, 32);
            label5.TabIndex = 4;
            label5.Text = "Available time:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(77, 292);
            label6.Name = "label6";
            label6.Size = new Size(82, 32);
            label6.TabIndex = 5;
            label6.Text = "Salary:";
            // 
            // tbxName
            // 
            tbxName.Location = new Point(176, 128);
            tbxName.Name = "tbxName";
            tbxName.Size = new Size(200, 39);
            tbxName.TabIndex = 6;
            // 
            // tbxUsername
            // 
            tbxUsername.Location = new Point(219, 180);
            tbxUsername.Name = "tbxUsername";
            tbxUsername.Size = new Size(200, 39);
            tbxUsername.TabIndex = 7;
            // 
            // tbxPassword
            // 
            tbxPassword.Location = new Point(209, 236);
            tbxPassword.Name = "tbxPassword";
            tbxPassword.Size = new Size(200, 39);
            tbxPassword.TabIndex = 8;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(509, 503);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(263, 71);
            btnCreate.TabIndex = 11;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // cklMorning
            // 
            cklMorning.AutoSize = true;
            cklMorning.Location = new Point(265, 346);
            cklMorning.Name = "cklMorning";
            cklMorning.Size = new Size(137, 36);
            cklMorning.TabIndex = 12;
            cklMorning.Text = "morning";
            cklMorning.UseVisualStyleBackColor = true;
            // 
            // cklAfternoon
            // 
            cklAfternoon.AutoSize = true;
            cklAfternoon.Location = new Point(265, 386);
            cklAfternoon.Name = "cklAfternoon";
            cklAfternoon.Size = new Size(151, 36);
            cklAfternoon.TabIndex = 13;
            cklAfternoon.Text = "afternoon";
            cklAfternoon.UseVisualStyleBackColor = true;
            // 
            // cklEvening
            // 
            cklEvening.AutoSize = true;
            cklEvening.Location = new Point(265, 428);
            cklEvening.Name = "cklEvening";
            cklEvening.Size = new Size(132, 36);
            cklEvening.TabIndex = 14;
            cklEvening.Text = "evening";
            cklEvening.UseVisualStyleBackColor = true;
            // 
            // numUpDownSalary
            // 
            numUpDownSalary.Location = new Point(176, 290);
            numUpDownSalary.Name = "numUpDownSalary";
            numUpDownSalary.Size = new Size(240, 39);
            numUpDownSalary.TabIndex = 15;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(164, 503);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(263, 71);
            btnBack.TabIndex = 16;
            btnBack.Text = "Go back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(512, 125);
            label7.Name = "label7";
            label7.Size = new Size(76, 32);
            label7.TabIndex = 17;
            label7.Text = "Email:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(512, 180);
            label8.Name = "label8";
            label8.Size = new Size(87, 32);
            label8.TabIndex = 18;
            label8.Text = "Phone:";
            // 
            // tbxEmail
            // 
            tbxEmail.Location = new Point(594, 122);
            tbxEmail.Name = "tbxEmail";
            tbxEmail.Size = new Size(200, 39);
            tbxEmail.TabIndex = 19;
            // 
            // tbxPhone
            // 
            tbxPhone.Location = new Point(605, 177);
            tbxPhone.Name = "tbxPhone";
            tbxPhone.Size = new Size(200, 39);
            tbxPhone.TabIndex = 20;
            // 
            // AdminAddingEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(928, 586);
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