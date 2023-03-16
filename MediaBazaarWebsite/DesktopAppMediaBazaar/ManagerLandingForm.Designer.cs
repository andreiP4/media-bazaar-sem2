namespace DesktopAppMediaBazaar
{
	partial class ManagerLandingForm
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
			btnShifts = new Button();
			btnEmployees = new Button();
			SuspendLayout();
			// 
			// labelWelcome
			// 
			labelWelcome.AutoSize = true;
			labelWelcome.Font = new Font("Segoe UI", 19F, FontStyle.Regular, GraphicsUnit.Point);
			labelWelcome.Location = new Point(68, 196);
			labelWelcome.Name = "labelWelcome";
			labelWelcome.Size = new Size(346, 68);
			labelWelcome.TabIndex = 0;
			labelWelcome.Text = "labelWelcome";
			// 
			// btnShifts
			// 
			btnShifts.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
			btnShifts.Location = new Point(637, 43);
			btnShifts.Name = "btnShifts";
			btnShifts.Size = new Size(282, 100);
			btnShifts.TabIndex = 4;
			btnShifts.Text = "Shifts";
			btnShifts.UseVisualStyleBackColor = true;
			// 
			// btnEmployees
			// 
			btnEmployees.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
			btnEmployees.Location = new Point(202, 43);
			btnEmployees.Name = "btnEmployees";
			btnEmployees.Size = new Size(282, 100);
			btnEmployees.TabIndex = 3;
			btnEmployees.Text = "Employees";
			btnEmployees.UseVisualStyleBackColor = true;
			// 
			// ManagerLandingForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1157, 655);
			Controls.Add(btnShifts);
			Controls.Add(btnEmployees);
			Controls.Add(labelWelcome);
			Name = "ManagerLandingForm";
			Text = "ManagerLandingForm";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label labelWelcome;
		private Button btnShifts;
		private Button btnEmployees;
	}
}