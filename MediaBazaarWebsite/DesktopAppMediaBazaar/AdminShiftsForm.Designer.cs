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
            btnAddMorning = new Button();
            btnDeleteMorning = new Button();
            label6 = new Label();
            btnDeleteAfternoon = new Button();
            btnAddAfternoon = new Button();
            btnDeleteEvening = new Button();
            btnAddEvening = new Button();
            btnRefresh = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(664, 18);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(149, 32);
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
            panel1.Location = new Point(1, 1);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(221, 642);
            panel1.TabIndex = 5;
            // 
            // btnCancelledShifts
            // 
            btnCancelledShifts.BackColor = Color.DarkOrange;
            btnCancelledShifts.FlatStyle = FlatStyle.Flat;
            btnCancelledShifts.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnCancelledShifts.ForeColor = Color.White;
            btnCancelledShifts.Location = new Point(-3, 428);
            btnCancelledShifts.Name = "btnCancelledShifts";
            btnCancelledShifts.Size = new Size(224, 75);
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
            btnLogout.Location = new Point(-3, 523);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(226, 75);
            btnLogout.TabIndex = 13;
            btnLogout.Text = "Log out";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnDepartments
            // 
            btnDepartments.BackColor = Color.MediumTurquoise;
            btnDepartments.FlatStyle = FlatStyle.Flat;
            btnDepartments.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnDepartments.ForeColor = Color.White;
            btnDepartments.Location = new Point(-3, 330);
            btnDepartments.Name = "btnDepartments";
            btnDepartments.Size = new Size(226, 75);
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
            btnEmployees.Location = new Point(-3, 137);
            btnEmployees.Margin = new Padding(2, 1, 2, 1);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(224, 72);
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
            btnShifts.Location = new Point(-5, 231);
            btnShifts.Margin = new Padding(2, 1, 2, 1);
            btnShifts.Name = "btnShifts";
            btnShifts.Size = new Size(226, 75);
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
            buttonSearch.Location = new Point(272, 318);
            buttonSearch.Margin = new Padding(2, 1, 2, 1);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(201, 46);
            buttonSearch.TabIndex = 16;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = false;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(604, 83);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(89, 23);
            label2.TabIndex = 6;
            label2.Text = "Morning";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(799, 79);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(106, 23);
            label3.TabIndex = 7;
            label3.Text = "Afternoon";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(1028, 79);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(86, 23);
            label4.TabIndex = 8;
            label4.Text = "Evening";
            // 
            // flowLayoutPanelMorning
            // 
            flowLayoutPanelMorning.AutoScroll = true;
            flowLayoutPanelMorning.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelMorning.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            flowLayoutPanelMorning.Location = new Point(571, 164);
            flowLayoutPanelMorning.Margin = new Padding(2, 1, 2, 1);
            flowLayoutPanelMorning.Name = "flowLayoutPanelMorning";
            flowLayoutPanelMorning.Size = new Size(156, 352);
            flowLayoutPanelMorning.TabIndex = 9;
            // 
            // monthCalendar1
            // 
            monthCalendar1.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            monthCalendar1.Location = new Point(301, 150);
            monthCalendar1.Margin = new Padding(5, 4, 5, 4);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 10;
            monthCalendar1.DateSelected += monthCalendar1_DateSelected;
            // 
            // comboBoxDepartment
            // 
            comboBoxDepartment.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            comboBoxDepartment.FormattingEnabled = true;
            comboBoxDepartment.Location = new Point(365, 78);
            comboBoxDepartment.Margin = new Padding(2, 1, 2, 1);
            comboBoxDepartment.Name = "comboBoxDepartment";
            comboBoxDepartment.Size = new Size(192, 29);
            comboBoxDepartment.TabIndex = 11;
            comboBoxDepartment.SelectedIndexChanged += comboBoxDepartment_SelectedIndexChanged;
            // 
            // flowLayoutPanelAfternoon
            // 
            flowLayoutPanelAfternoon.AutoScroll = true;
            flowLayoutPanelAfternoon.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelAfternoon.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            flowLayoutPanelAfternoon.Location = new Point(781, 164);
            flowLayoutPanelAfternoon.Margin = new Padding(2, 1, 2, 1);
            flowLayoutPanelAfternoon.Name = "flowLayoutPanelAfternoon";
            flowLayoutPanelAfternoon.Size = new Size(156, 352);
            flowLayoutPanelAfternoon.TabIndex = 10;
            // 
            // flowLayoutPanelEvening
            // 
            flowLayoutPanelEvening.AutoScroll = true;
            flowLayoutPanelEvening.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelEvening.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            flowLayoutPanelEvening.Location = new Point(1002, 164);
            flowLayoutPanelEvening.Margin = new Padding(2, 1, 2, 1);
            flowLayoutPanelEvening.Name = "flowLayoutPanelEvening";
            flowLayoutPanelEvening.Size = new Size(156, 352);
            flowLayoutPanelEvening.TabIndex = 10;
            // 
            // lblSelectedDate
            // 
            lblSelectedDate.AutoSize = true;
            lblSelectedDate.Font = new Font("Century Gothic", 13.125F, FontStyle.Bold, GraphicsUnit.Point);
            lblSelectedDate.Location = new Point(301, 113);
            lblSelectedDate.Margin = new Padding(2, 0, 2, 0);
            lblSelectedDate.Name = "lblSelectedDate";
            lblSelectedDate.Size = new Size(0, 22);
            lblSelectedDate.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(233, 79);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(123, 21);
            label5.TabIndex = 17;
            label5.Text = "Department:";
            // 
            // btnAddMorning
            // 
            btnAddMorning.BackColor = Color.SeaGreen;
            btnAddMorning.FlatStyle = FlatStyle.Flat;
            btnAddMorning.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnAddMorning.ForeColor = Color.White;
            btnAddMorning.Location = new Point(571, 113);
            btnAddMorning.Margin = new Padding(2, 1, 2, 1);
            btnAddMorning.Name = "btnAddMorning";
            btnAddMorning.Size = new Size(76, 36);
            btnAddMorning.TabIndex = 18;
            btnAddMorning.Text = "Add";
            btnAddMorning.UseVisualStyleBackColor = false;
            btnAddMorning.Click += btnAddMorning_Click;
            // 
            // btnDeleteMorning
            // 
            btnDeleteMorning.BackColor = Color.IndianRed;
            btnDeleteMorning.FlatStyle = FlatStyle.Flat;
            btnDeleteMorning.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnDeleteMorning.ForeColor = Color.White;
            btnDeleteMorning.Location = new Point(652, 113);
            btnDeleteMorning.Margin = new Padding(2, 1, 2, 1);
            btnDeleteMorning.Name = "btnDeleteMorning";
            btnDeleteMorning.Size = new Size(76, 36);
            btnDeleteMorning.TabIndex = 19;
            btnDeleteMorning.Text = "Delete";
            btnDeleteMorning.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(233, 113);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(51, 21);
            label6.TabIndex = 22;
            label6.Text = "Day:";
            // 
            // btnDeleteAfternoon
            // 
            btnDeleteAfternoon.BackColor = Color.IndianRed;
            btnDeleteAfternoon.FlatStyle = FlatStyle.Flat;
            btnDeleteAfternoon.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnDeleteAfternoon.ForeColor = Color.White;
            btnDeleteAfternoon.Location = new Point(862, 110);
            btnDeleteAfternoon.Margin = new Padding(2, 1, 2, 1);
            btnDeleteAfternoon.Name = "btnDeleteAfternoon";
            btnDeleteAfternoon.Size = new Size(76, 36);
            btnDeleteAfternoon.TabIndex = 24;
            btnDeleteAfternoon.Text = "Delete";
            btnDeleteAfternoon.UseVisualStyleBackColor = false;
            // 
            // btnAddAfternoon
            // 
            btnAddAfternoon.BackColor = Color.SeaGreen;
            btnAddAfternoon.FlatStyle = FlatStyle.Flat;
            btnAddAfternoon.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnAddAfternoon.ForeColor = Color.White;
            btnAddAfternoon.Location = new Point(781, 110);
            btnAddAfternoon.Margin = new Padding(2, 1, 2, 1);
            btnAddAfternoon.Name = "btnAddAfternoon";
            btnAddAfternoon.Size = new Size(76, 36);
            btnAddAfternoon.TabIndex = 23;
            btnAddAfternoon.Text = "Add";
            btnAddAfternoon.UseVisualStyleBackColor = false;
            btnAddAfternoon.Click += btnAddAfternoon_Click;
            // 
            // btnDeleteEvening
            // 
            btnDeleteEvening.BackColor = Color.IndianRed;
            btnDeleteEvening.FlatStyle = FlatStyle.Flat;
            btnDeleteEvening.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnDeleteEvening.ForeColor = Color.White;
            btnDeleteEvening.Location = new Point(1082, 110);
            btnDeleteEvening.Margin = new Padding(2, 1, 2, 1);
            btnDeleteEvening.Name = "btnDeleteEvening";
            btnDeleteEvening.Size = new Size(76, 36);
            btnDeleteEvening.TabIndex = 26;
            btnDeleteEvening.Text = "Delete";
            btnDeleteEvening.UseVisualStyleBackColor = false;
            // 
            // btnAddEvening
            // 
            btnAddEvening.BackColor = Color.SeaGreen;
            btnAddEvening.FlatStyle = FlatStyle.Flat;
            btnAddEvening.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnAddEvening.ForeColor = Color.White;
            btnAddEvening.Location = new Point(1002, 110);
            btnAddEvening.Margin = new Padding(2, 1, 2, 1);
            btnAddEvening.Name = "btnAddEvening";
            btnAddEvening.Size = new Size(76, 36);
            btnAddEvening.TabIndex = 25;
            btnAddEvening.Text = "Add";
            btnAddEvening.UseVisualStyleBackColor = false;
            btnAddEvening.Click += btnAddEvening_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.LightSeaGreen;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Century Gothic", 16.875F, FontStyle.Regular, GraphicsUnit.Point);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(484, 318);
            btnRefresh.Margin = new Padding(2, 1, 2, 1);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(49, 46);
            btnRefresh.TabIndex = 27;
            btnRefresh.Text = "🔄";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // AdminShiftsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1213, 626);
            Controls.Add(btnRefresh);
            Controls.Add(btnDeleteEvening);
            Controls.Add(btnAddEvening);
            Controls.Add(btnDeleteAfternoon);
            Controls.Add(btnAddAfternoon);
            Controls.Add(label6);
            Controls.Add(btnDeleteMorning);
            Controls.Add(btnAddMorning);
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
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(2, 1, 2, 1);
            Name = "AdminShiftsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminShiftsForm";
            FormClosing += AdminShiftsForm_FormClosing;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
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
        private Button btnAddMorning;
        private Button btnDeleteMorning;
        private Label label6;
        private Button btnDeleteAfternoon;
        private Button btnAddAfternoon;
        private Button btnDeleteEvening;
        private Button btnAddEvening;
        private Button btnRefresh;
    }
}
