namespace DesktopAppMediaBazaar
{
	partial class AdminShiftsForm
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
			lbxShifts = new ListBox();
			btnAdd = new Button();
			btnDelete = new Button();
			label1 = new Label();
			panel1 = new Panel();
			btnCancelledShifts = new Button();
			btnLogout = new Button();
			btnDepartments = new Button();
			btnEmployees = new Button();
			btnShifts = new Button();
			buttonSearch = new Button();
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			flowLayoutPanelMorning = new FlowLayoutPanel();
			monthCalendar1 = new MonthCalendar();
			comboBoxDepartment = new ComboBox();
			flowLayoutPanelAfternoon = new FlowLayoutPanel();
			flowLayoutPanelEvening = new FlowLayoutPanel();
			lblSelectedDate = new Label();
			label5 = new Label();
			panel1.SuspendLayout();
			SuspendLayout();
			// 
			// lbxShifts
			// 
			lbxShifts.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			lbxShifts.FormattingEnabled = true;
			lbxShifts.ItemHeight = 34;
			lbxShifts.Location = new Point(532, 877);
			lbxShifts.Margin = new Padding(4, 2, 4, 2);
			lbxShifts.Name = "lbxShifts";
			lbxShifts.Size = new Size(812, 344);
			lbxShifts.TabIndex = 0;
			// 
			// btnAdd
			// 
			btnAdd.BackColor = Color.FromArgb(64, 64, 64);
			btnAdd.FlatStyle = FlatStyle.Flat;
			btnAdd.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnAdd.ForeColor = Color.White;
			btnAdd.Location = new Point(1506, 819);
			btnAdd.Margin = new Padding(4, 2, 4, 2);
			btnAdd.Name = "btnAdd";
			btnAdd.Size = new Size(526, 176);
			btnAdd.TabIndex = 1;
			btnAdd.Text = "Add a new Shift";
			btnAdd.UseVisualStyleBackColor = false;
			btnAdd.Click += btnAdd_Click;
			// 
			// btnDelete
			// 
			btnDelete.BackColor = Color.FromArgb(64, 64, 64);
			btnDelete.FlatStyle = FlatStyle.Flat;
			btnDelete.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
			btnDelete.ForeColor = Color.White;
			btnDelete.Location = new Point(1506, 1054);
			btnDelete.Margin = new Padding(4, 2, 4, 2);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(526, 174);
			btnDelete.TabIndex = 3;
			btnDelete.Text = "Delete the selected shift";
			btnDelete.UseVisualStyleBackColor = false;
			btnDelete.Click += btnDelete_Click;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
			label1.Location = new Point(870, 48);
			label1.Margin = new Padding(4, 0, 4, 0);
			label1.Name = "label1";
			label1.Size = new Size(257, 55);
			label1.TabIndex = 3;
			label1.Text = "Shifts Page";
			// 
			// panel1
			// 
			panel1.BackColor = Color.FromArgb(64, 64, 64);
			panel1.Controls.Add(btnCancelledShifts);
			panel1.Controls.Add(btnLogout);
			panel1.Controls.Add(btnDepartments);
			panel1.Controls.Add(btnEmployees);
			panel1.Controls.Add(btnShifts);
			panel1.Location = new Point(2, 2);
			panel1.Margin = new Padding(4, 2, 4, 2);
			panel1.Name = "panel1";
			panel1.Size = new Size(378, 1284);
			panel1.TabIndex = 5;
			// 
			// btnCancelledShifts
			// 
			btnCancelledShifts.BackColor = Color.DarkOrange;
			btnCancelledShifts.FlatStyle = FlatStyle.Flat;
			btnCancelledShifts.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
			btnCancelledShifts.ForeColor = Color.White;
			btnCancelledShifts.Location = new Point(-5, 855);
			btnCancelledShifts.Margin = new Padding(6);
			btnCancelledShifts.Name = "btnCancelledShifts";
			btnCancelledShifts.Size = new Size(384, 150);
			btnCancelledShifts.TabIndex = 15;
			btnCancelledShifts.Text = "Cancelled shifts";
			btnCancelledShifts.UseVisualStyleBackColor = false;
			btnCancelledShifts.Click += btnCancelledShifts_Click;
			// 
			// btnLogout
			// 
			btnLogout.BackColor = Color.IndianRed;
			btnLogout.FlatStyle = FlatStyle.Flat;
			btnLogout.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
			btnLogout.ForeColor = Color.White;
			btnLogout.Location = new Point(-6, 1046);
			btnLogout.Margin = new Padding(6);
			btnLogout.Name = "btnLogout";
			btnLogout.Size = new Size(388, 150);
			btnLogout.TabIndex = 13;
			btnLogout.Text = "Log out";
			btnLogout.UseVisualStyleBackColor = false;
			// 
			// btnDepartments
			// 
			btnDepartments.BackColor = Color.MediumTurquoise;
			btnDepartments.FlatStyle = FlatStyle.Flat;
			btnDepartments.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
			btnDepartments.ForeColor = Color.White;
			btnDepartments.Location = new Point(-6, 660);
			btnDepartments.Margin = new Padding(6);
			btnDepartments.Name = "btnDepartments";
			btnDepartments.Size = new Size(388, 150);
			btnDepartments.TabIndex = 3;
			btnDepartments.Text = "Departments";
			btnDepartments.UseVisualStyleBackColor = false;
			btnDepartments.Click += btnDepartments_Click;
			// 
			// btnEmployees
			// 
			btnEmployees.BackColor = Color.Teal;
			btnEmployees.FlatStyle = FlatStyle.Flat;
			btnEmployees.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			btnEmployees.ForeColor = Color.White;
			btnEmployees.Location = new Point(-6, 274);
			btnEmployees.Margin = new Padding(4, 2, 4, 2);
			btnEmployees.Name = "btnEmployees";
			btnEmployees.Size = new Size(384, 144);
			btnEmployees.TabIndex = 1;
			btnEmployees.Text = "Employees";
			btnEmployees.UseVisualStyleBackColor = false;
			btnEmployees.Click += btnEmployees_Click;
			// 
			// btnShifts
			// 
			btnShifts.BackColor = Color.MediumSeaGreen;
			btnShifts.FlatStyle = FlatStyle.Flat;
			btnShifts.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			btnShifts.ForeColor = Color.White;
			btnShifts.Location = new Point(-8, 462);
			btnShifts.Margin = new Padding(4, 2, 4, 2);
			btnShifts.Name = "btnShifts";
			btnShifts.Size = new Size(388, 150);
			btnShifts.TabIndex = 2;
			btnShifts.Text = "Shifts";
			btnShifts.UseVisualStyleBackColor = false;
			btnShifts.Click += btnShifts_Click;
			// 
			// buttonSearch
			// 
			buttonSearch.BackColor = Color.RoyalBlue;
			buttonSearch.FlatStyle = FlatStyle.Flat;
			buttonSearch.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			buttonSearch.ForeColor = Color.White;
			buttonSearch.Location = new Point(466, 639);
			buttonSearch.Margin = new Padding(4, 2, 4, 2);
			buttonSearch.Name = "buttonSearch";
			buttonSearch.Size = new Size(368, 92);
			buttonSearch.TabIndex = 16;
			buttonSearch.Text = "Search";
			buttonSearch.UseVisualStyleBackColor = false;
			buttonSearch.Click += buttonSearch_Click;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			label2.Location = new Point(1006, 158);
			label2.Name = "label2";
			label2.Size = new Size(141, 37);
			label2.TabIndex = 6;
			label2.Text = "Morning";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			label3.Location = new Point(1369, 158);
			label3.Name = "label3";
			label3.Size = new Size(167, 37);
			label3.TabIndex = 7;
			label3.Text = "Afternoon";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			label4.Location = new Point(1744, 158);
			label4.Name = "label4";
			label4.Size = new Size(139, 37);
			label4.TabIndex = 8;
			label4.Text = "Evening";
			// 
			// flowLayoutPanelMorning
			// 
			flowLayoutPanelMorning.AutoScroll = true;
			flowLayoutPanelMorning.FlowDirection = FlowDirection.TopDown;
			flowLayoutPanelMorning.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			flowLayoutPanelMorning.Location = new Point(967, 257);
			flowLayoutPanelMorning.Name = "flowLayoutPanelMorning";
			flowLayoutPanelMorning.Size = new Size(267, 474);
			flowLayoutPanelMorning.TabIndex = 9;
			// 
			// monthCalendar1
			// 
			monthCalendar1.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			monthCalendar1.Location = new Point(532, 315);
			monthCalendar1.Margin = new Padding(8);
			monthCalendar1.Name = "monthCalendar1";
			monthCalendar1.TabIndex = 10;
			monthCalendar1.DateSelected += monthCalendar1_DateSelected;
			// 
			// comboBoxDepartment
			// 
			comboBoxDepartment.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			comboBoxDepartment.FormattingEnabled = true;
			comboBoxDepartment.Location = new Point(613, 234);
			comboBoxDepartment.Name = "comboBoxDepartment";
			comboBoxDepartment.Size = new Size(326, 45);
			comboBoxDepartment.TabIndex = 11;
			comboBoxDepartment.SelectedIndexChanged += comboBoxDepartment_SelectedIndexChanged;
			// 
			// flowLayoutPanelAfternoon
			// 
			flowLayoutPanelAfternoon.AutoScroll = true;
			flowLayoutPanelAfternoon.FlowDirection = FlowDirection.TopDown;
			flowLayoutPanelAfternoon.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			flowLayoutPanelAfternoon.Location = new Point(1327, 257);
			flowLayoutPanelAfternoon.Name = "flowLayoutPanelAfternoon";
			flowLayoutPanelAfternoon.Size = new Size(262, 474);
			flowLayoutPanelAfternoon.TabIndex = 10;
			// 
			// flowLayoutPanelEvening
			// 
			flowLayoutPanelEvening.AutoScroll = true;
			flowLayoutPanelEvening.FlowDirection = FlowDirection.TopDown;
			flowLayoutPanelEvening.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			flowLayoutPanelEvening.Location = new Point(1706, 257);
			flowLayoutPanelEvening.Name = "flowLayoutPanelEvening";
			flowLayoutPanelEvening.Size = new Size(267, 474);
			flowLayoutPanelEvening.TabIndex = 10;
			// 
			// lblSelectedDate
			// 
			lblSelectedDate.AutoSize = true;
			lblSelectedDate.Font = new Font("Century Gothic", 13.125F, FontStyle.Bold, GraphicsUnit.Point);
			lblSelectedDate.Location = new Point(1389, 68);
			lblSelectedDate.Name = "lblSelectedDate";
			lblSelectedDate.Size = new Size(88, 37);
			lblSelectedDate.TabIndex = 12;
			lblSelectedDate.Text = "Date";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
			label5.Location = new Point(387, 237);
			label5.Name = "label5";
			label5.Size = new Size(207, 37);
			label5.TabIndex = 17;
			label5.Text = "Department:";
			// 
			// AdminShiftsForm
			// 
			AutoScaleDimensions = new SizeF(12F, 30F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2306, 1288);
			Controls.Add(label5);
			Controls.Add(buttonSearch);
			Controls.Add(lblSelectedDate);
			Controls.Add(flowLayoutPanelEvening);
			Controls.Add(flowLayoutPanelAfternoon);
			Controls.Add(comboBoxDepartment);
			Controls.Add(monthCalendar1);
			Controls.Add(flowLayoutPanelMorning);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(panel1);
			Controls.Add(label1);
			Controls.Add(btnDelete);
			Controls.Add(btnAdd);
			Controls.Add(lbxShifts);
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Margin = new Padding(4, 2, 4, 2);
			Name = "AdminShiftsForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "AdminShiftsForm";
			FormClosing += AdminShiftsForm_FormClosing;
			panel1.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private ListBox lbxShifts;
		private Button btnAdd;
		private Button btnDelete;
		private Label label1;
		private Panel panel1;
		private Button btnLogout;
		private Button btnDepartments;
		private Button btnEmployees;
		private Button btnShifts;
		private Button btnCancelledShifts;
		private Label label2;
		private Label label3;
		private Label label4;
		private FlowLayoutPanel flowLayoutPanelMorning;
		private MonthCalendar monthCalendar1;
		private ComboBox comboBoxDepartment;
		private FlowLayoutPanel flowLayoutPanelAfternoon;
		private FlowLayoutPanel flowLayoutPanelEvening;
		private Label lblSelectedDate;
		private Button buttonSearch;
		private Label label5;
	}
}