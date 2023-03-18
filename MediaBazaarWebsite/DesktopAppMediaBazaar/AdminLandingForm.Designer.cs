namespace DesktopAppMediaBazaar
{
	partial class AdminLandingForm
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
			this.labelWelcome = new System.Windows.Forms.Label();
			this.btnEmployees = new System.Windows.Forms.Button();
			this.btnShifts = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// labelWelcome
			// 
			this.labelWelcome.AutoSize = true;
			this.labelWelcome.Font = new System.Drawing.Font("Century Gothic", 19.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.labelWelcome.Location = new System.Drawing.Point(298, 64);
			this.labelWelcome.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.labelWelcome.Name = "labelWelcome";
			this.labelWelcome.Size = new System.Drawing.Size(202, 32);
			this.labelWelcome.TabIndex = 0;
			this.labelWelcome.Text = "labelWelcome";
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
			this.btnEmployees.Click += new System.EventHandler(this.btnEmployees_Click);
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
			this.btnShifts.Click += new System.EventHandler(this.btnShifts_Click);
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.panel1.Controls.Add(this.btnEmployees);
			this.panel1.Controls.Add(this.btnShifts);
			this.panel1.Location = new System.Drawing.Point(1, -2);
			this.panel1.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(221, 642);
			this.panel1.TabIndex = 3;
			// 
			// AdminLandingForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1036, 497);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.labelWelcome);
			this.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.Name = "AdminLandingForm";
			this.Text = "AdminLandingPage";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AdminLandingForm_FormClosing);
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private Label labelWelcome;
		private Button btnEmployees;
		private Button btnShifts;
		private Panel panel1;
	}
}