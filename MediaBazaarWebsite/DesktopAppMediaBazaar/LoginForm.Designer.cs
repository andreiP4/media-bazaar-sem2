namespace DesktopAppMediaBazaar
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			txbUsername = new TextBox();
			txbPassword = new TextBox();
			btnLogin = new Button();
			panel1 = new Panel();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 19F, FontStyle.Regular, GraphicsUnit.Point);
			label1.Location = new Point(1252, 290);
			label1.Name = "label1";
			label1.Size = new Size(278, 68);
			label1.TabIndex = 0;
			label1.Text = "Login Page";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			label2.Location = new Point(1106, 446);
			label2.Name = "label2";
			label2.Size = new Size(209, 54);
			label2.TabIndex = 1;
			label2.Text = "Username:";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			label3.Location = new Point(1106, 534);
			label3.Name = "label3";
			label3.Size = new Size(197, 54);
			label3.TabIndex = 2;
			label3.Text = "Password:";
			// 
			// txbUsername
			// 
			txbUsername.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			txbUsername.Location = new Point(1321, 443);
			txbUsername.Name = "txbUsername";
			txbUsername.Size = new Size(349, 61);
			txbUsername.TabIndex = 3;
			// 
			// txbPassword
			// 
			txbPassword.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
			txbPassword.Location = new Point(1309, 531);
			txbPassword.Name = "txbPassword";
			txbPassword.PasswordChar = '*';
			txbPassword.Size = new Size(361, 61);
			txbPassword.TabIndex = 4;
			// 
			// btnLogin
			// 
			btnLogin.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
			btnLogin.Location = new Point(1166, 664);
			btnLogin.Name = "btnLogin";
			btnLogin.Size = new Size(470, 101);
			btnLogin.TabIndex = 5;
			btnLogin.Text = "Login";
			btnLogin.UseVisualStyleBackColor = true;
			btnLogin.Click += btnLogin_Click;
			// 
			// panel1
			// 
			panel1.Location = new Point(268, 104);
			panel1.Name = "panel1";
			panel1.Size = new Size(400, 200);
			panel1.TabIndex = 6;
			// 
			// LoginForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2178, 1360);
			Controls.Add(panel1);
			Controls.Add(btnLogin);
			Controls.Add(txbPassword);
			Controls.Add(txbUsername);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Margin = new Padding(5);
			Name = "LoginForm";
			Text = "Form1";
			WindowState = FormWindowState.Maximized;
			ResumeLayout(false);
			PerformLayout();
        }

		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private TextBox txbUsername;
		private TextBox txbPassword;
		private Button btnLogin;
		private Panel panel1;
	}
}