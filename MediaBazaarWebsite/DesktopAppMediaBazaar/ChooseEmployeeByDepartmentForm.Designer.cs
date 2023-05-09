namespace DesktopAppMediaBazaar
{
	partial class ChooseEmployeeByDepartmentForm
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
			txbSearch = new TextBox();
			label1 = new Label();
			lbxEmployees = new ListBox();
			btnSearch = new Button();
			btnAdd = new Button();
			SuspendLayout();
			// 
			// txbSearch
			// 
			txbSearch.Font = new Font("Century Gothic", 14F, FontStyle.Regular, GraphicsUnit.Point);
			txbSearch.Location = new Point(53, 168);
			txbSearch.Name = "txbSearch";
			txbSearch.Size = new Size(598, 53);
			txbSearch.TabIndex = 0;
			txbSearch.TextChanged += txbSearch_TextChanged;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point);
			label1.Location = new Point(121, 44);
			label1.Name = "label1";
			label1.Size = new Size(410, 52);
			label1.TabIndex = 1;
			label1.Text = "Choose employee";
			// 
			// lbxEmployees
			// 
			lbxEmployees.FormattingEnabled = true;
			lbxEmployees.ItemHeight = 39;
			lbxEmployees.Location = new Point(53, 258);
			lbxEmployees.Name = "lbxEmployees";
			lbxEmployees.Size = new Size(691, 667);
			lbxEmployees.TabIndex = 2;
			// 
			// btnSearch
			// 
			btnSearch.BackColor = Color.Black;
			btnSearch.FlatStyle = FlatStyle.Flat;
			btnSearch.ForeColor = Color.White;
			btnSearch.Location = new Point(671, 168);
			btnSearch.Name = "btnSearch";
			btnSearch.Size = new Size(73, 53);
			btnSearch.TabIndex = 3;
			btnSearch.Text = "🔍";
			btnSearch.UseVisualStyleBackColor = false;
			// 
			// btnAdd
			// 
			btnAdd.BackColor = Color.SeaGreen;
			btnAdd.FlatStyle = FlatStyle.Flat;
			btnAdd.ForeColor = Color.White;
			btnAdd.Location = new Point(636, 20);
			btnAdd.Name = "btnAdd";
			btnAdd.Size = new Size(150, 76);
			btnAdd.TabIndex = 4;
			btnAdd.Text = "Add";
			btnAdd.UseVisualStyleBackColor = false;
			btnAdd.Click += btnAdd_Click;
			// 
			// ChooseEmployeeByDepartmentForm
			// 
			AutoScaleDimensions = new SizeF(19F, 39F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(798, 947);
			Controls.Add(btnAdd);
			Controls.Add(btnSearch);
			Controls.Add(lbxEmployees);
			Controls.Add(label1);
			Controls.Add(txbSearch);
			Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			Margin = new Padding(4);
			Name = "ChooseEmployeeByDepartmentForm";
			Text = "ChooseEmployeeByDepartmentForm";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txbSearch;
		private Label label1;
		private ListBox lbxEmployees;
		private Button btnSearch;
		private Button btnAdd;
	}
}