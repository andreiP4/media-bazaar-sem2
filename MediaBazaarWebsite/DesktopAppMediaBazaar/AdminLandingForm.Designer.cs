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
			labelWelcome = new Label();
			btnEmployees = new Button();
			btnShifts = new Button();
			SuspendLayout();
			// 
			// labelWelcome
			// 
			labelWelcome.AutoSize = true;
			labelWelcome.Font = new Font("Segoe UI", 19F, FontStyle.Regular, GraphicsUnit.Point);
			labelWelcome.Location = new Point(82, 220);
			labelWelcome.Name = "labelWelcome";
			labelWelcome.Size = new Size(346, 68);
			labelWelcome.TabIndex = 0;
			labelWelcome.Text = "labelWelcome";
			// 
			// btnEmployees
			// 
			btnEmployees.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
			btnEmployees.Location = new Point(134, 29);
			btnEmployees.Name = "btnEmployees";
			btnEmployees.Size = new Size(282, 100);
			btnEmployees.TabIndex = 1;
			btnEmployees.Text = "Employees";
			btnEmployees.UseVisualStyleBackColor = true;
			btnEmployees.Click += btnEmployees_Click;
			// 
			// btnShifts
			// 
			btnShifts.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
			btnShifts.Location = new Point(569, 29);
			btnShifts.Name = "btnShifts";
			btnShifts.Size = new Size(282, 100);
			btnShifts.TabIndex = 2;
			btnShifts.Text = "Shifts";
			btnShifts.UseVisualStyleBackColor = true;
			btnShifts.Click += btnShifts_Click;
			// 
			// AdminLandingForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(978, 521);
			Controls.Add(btnShifts);
			Controls.Add(btnEmployees);
			Controls.Add(labelWelcome);
			Name = "AdminLandingForm";
			Text = "AdminLandingPage";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label labelWelcome;
		private Button btnEmployees;
		private Button btnShifts;
	}
}