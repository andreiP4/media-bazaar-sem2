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
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Century Gothic", 19F, FontStyle.Regular, GraphicsUnit.Point);
			label1.Location = new Point(1064, 393);
			label1.Margin = new Padding(4, 0, 4, 0);
			label1.Name = "label1";
			label1.Size = new Size(305, 62);
			label1.TabIndex = 0;
			label1.Text = "Login Page";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Century Gothic", 13F, FontStyle.Regular, GraphicsUnit.Point);
			label2.Location = new Point(919, 548);
			label2.Margin = new Padding(4, 0, 4, 0);
			label2.Name = "label2";
			label2.Size = new Size(197, 42);
			label2.TabIndex = 1;
			label2.Text = "Username:";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Century Gothic", 13F, FontStyle.Regular, GraphicsUnit.Point);
			label3.Location = new Point(919, 636);
			label3.Margin = new Padding(4, 0, 4, 0);
			label3.Name = "label3";
			label3.Size = new Size(186, 42);
			label3.TabIndex = 2;
			label3.Text = "Password:";
			// 
			// txbUsername
			// 
			txbUsername.Font = new Font("Century Gothic", 13F, FontStyle.Regular, GraphicsUnit.Point);
			txbUsername.Location = new Point(1122, 548);
			txbUsername.Margin = new Padding(4, 2, 4, 2);
			txbUsername.Name = "txbUsername";
			txbUsername.Size = new Size(361, 50);
			txbUsername.TabIndex = 3;
			txbUsername.Text = "admin1";
			// 
			// txbPassword
			// 
			txbPassword.Font = new Font("Century Gothic", 13F, FontStyle.Regular, GraphicsUnit.Point);
			txbPassword.Location = new Point(1122, 634);
			txbPassword.Margin = new Padding(4, 2, 4, 2);
			txbPassword.Name = "txbPassword";
			txbPassword.PasswordChar = '*';
			txbPassword.Size = new Size(361, 50);
			txbPassword.TabIndex = 4;
			txbPassword.Text = "123";
			// 
			// btnLogin
			// 
			btnLogin.BackColor = Color.FromArgb(64, 64, 64);
			btnLogin.FlatStyle = FlatStyle.Flat;
			btnLogin.Font = new Font("Century Gothic", 15F, FontStyle.Regular, GraphicsUnit.Point);
			btnLogin.ForeColor = Color.White;
			btnLogin.Location = new Point(979, 766);
			btnLogin.Margin = new Padding(4, 2, 4, 2);
			btnLogin.Name = "btnLogin";
			btnLogin.Size = new Size(470, 100);
			btnLogin.TabIndex = 5;
			btnLogin.Text = "Login";
			btnLogin.UseVisualStyleBackColor = false;
			btnLogin.Click += btnLogin_Click;
			// 
			// LoginForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2498, 1374);
			Controls.Add(btnLogin);
			Controls.Add(txbPassword);
			Controls.Add(txbUsername);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Margin = new Padding(6, 4, 6, 4);
			Name = "LoginForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Form1";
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
	}
}