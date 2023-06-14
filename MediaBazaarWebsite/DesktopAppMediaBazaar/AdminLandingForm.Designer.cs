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
            panel1 = new Panel();
            btnHome = new Button();
            btnCancelledShifts = new Button();
            btnLogout = new Button();
            btnDepartments = new Button();
            btnEmployees = new Button();
            btnShifts = new Button();
            btnEdit = new Button();
            lbAnnouncements = new ListBox();
            lblTitle = new Label();
            lblDetails = new Label();
            lblStart = new Label();
            lblEndDate = new Label();
            btnDelete = new Button();
            btnCreate = new Button();
            tbTitle = new TextBox();
            tbDetails = new TextBox();
            btnSubmit = new Button();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            label1 = new Label();
            rBtnPast = new RadioButton();
            rBtnFuture = new RadioButton();
            rBtnAll = new RadioButton();
            rBtnCurrent = new RadioButton();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
            labelWelcome.Location = new Point(343, 52);
            labelWelcome.Margin = new Padding(2, 0, 2, 0);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(244, 39);
            labelWelcome.TabIndex = 0;
            labelWelcome.Text = "labelWelcome";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.Controls.Add(btnHome);
            panel1.Controls.Add(btnCancelledShifts);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnDepartments);
            panel1.Controls.Add(btnEmployees);
            panel1.Controls.Add(btnShifts);
            panel1.Location = new Point(0, 1);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(253, 856);
            panel1.TabIndex = 5;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.Indigo;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(-1, 51);
            btnHome.Margin = new Padding(2, 1, 2, 1);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(256, 96);
            btnHome.TabIndex = 19;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // btnCancelledShifts
            // 
            btnCancelledShifts.BackColor = Color.DarkOrange;
            btnCancelledShifts.FlatStyle = FlatStyle.Flat;
            btnCancelledShifts.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnCancelledShifts.ForeColor = Color.White;
            btnCancelledShifts.Location = new Point(-3, 569);
            btnCancelledShifts.Margin = new Padding(3, 4, 3, 4);
            btnCancelledShifts.Name = "btnCancelledShifts";
            btnCancelledShifts.Size = new Size(256, 100);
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
            btnLogout.Location = new Point(-3, 697);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(258, 100);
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
            btnDepartments.Location = new Point(-3, 440);
            btnDepartments.Margin = new Padding(3, 4, 3, 4);
            btnDepartments.Name = "btnDepartments";
            btnDepartments.Size = new Size(258, 100);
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
            btnEmployees.Location = new Point(-3, 183);
            btnEmployees.Margin = new Padding(2, 1, 2, 1);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(256, 96);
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
            btnShifts.Location = new Point(-6, 308);
            btnShifts.Margin = new Padding(2, 1, 2, 1);
            btnShifts.Name = "btnShifts";
            btnShifts.Size = new Size(258, 100);
            btnShifts.TabIndex = 2;
            btnShifts.Text = "Shifts";
            btnShifts.UseVisualStyleBackColor = false;
            btnShifts.Click += btnShifts_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Blue;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(418, 659);
            btnEdit.Margin = new Padding(2, 1, 2, 1);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(169, 55);
            btnEdit.TabIndex = 20;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // lbAnnouncements
            // 
            lbAnnouncements.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lbAnnouncements.FormattingEnabled = true;
            lbAnnouncements.ItemHeight = 23;
            lbAnnouncements.Location = new Point(343, 233);
            lbAnnouncements.Name = "lbAnnouncements";
            lbAnnouncements.Size = new Size(557, 280);
            lbAnnouncements.TabIndex = 21;
            lbAnnouncements.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Century Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            lblTitle.Location = new Point(973, 270);
            lblTitle.Margin = new Padding(2, 0, 2, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(64, 27);
            lblTitle.TabIndex = 22;
            lblTitle.Text = "Title:";
            lblTitle.Visible = false;
            // 
            // lblDetails
            // 
            lblDetails.AutoSize = true;
            lblDetails.Font = new Font("Century Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            lblDetails.Location = new Point(942, 321);
            lblDetails.Margin = new Padding(2, 0, 2, 0);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(95, 27);
            lblDetails.TabIndex = 23;
            lblDetails.Text = "Details:";
            lblDetails.Visible = false;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Font = new Font("Century Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            lblStart.Location = new Point(907, 381);
            lblStart.Margin = new Padding(2, 0, 2, 0);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(130, 27);
            lblStart.TabIndex = 24;
            lblStart.Text = "Start Date:";
            lblStart.Visible = false;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Font = new Font("Century Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            lblEndDate.Location = new Point(915, 437);
            lblEndDate.Margin = new Padding(2, 0, 2, 0);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(122, 27);
            lblEndDate.TabIndex = 25;
            lblEndDate.Text = "End Date:";
            lblEndDate.Visible = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(615, 659);
            btnDelete.Margin = new Padding(2, 1, 2, 1);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(169, 55);
            btnDelete.TabIndex = 26;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.DarkSlateGray;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(418, 726);
            btnCreate.Margin = new Padding(2, 1, 2, 1);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(366, 42);
            btnCreate.TabIndex = 27;
            btnCreate.Text = "Create Announcement";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // tbTitle
            // 
            tbTitle.Location = new Point(1069, 270);
            tbTitle.Name = "tbTitle";
            tbTitle.Size = new Size(250, 27);
            tbTitle.TabIndex = 28;
            tbTitle.Visible = false;
            // 
            // tbDetails
            // 
            tbDetails.Location = new Point(1069, 321);
            tbDetails.Name = "tbDetails";
            tbDetails.Size = new Size(250, 27);
            tbDetails.TabIndex = 29;
            tbDetails.Visible = false;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.Blue;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Century Gothic", 13.125F, FontStyle.Regular, GraphicsUnit.Point);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(1046, 583);
            btnSubmit.Margin = new Padding(2, 1, 2, 1);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(169, 55);
            btnSubmit.TabIndex = 32;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Visible = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(1069, 381);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 33;
            dateTimePicker1.Visible = false;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(1069, 439);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(250, 27);
            dateTimePicker2.TabIndex = 34;
            dateTimePicker2.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(343, 165);
            label1.Name = "label1";
            label1.Size = new Size(138, 23);
            label1.TabIndex = 35;
            label1.Text = "Filter by time:";
            // 
            // rBtnPast
            // 
            rBtnPast.AutoSize = true;
            rBtnPast.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            rBtnPast.Location = new Point(615, 165);
            rBtnPast.Name = "rBtnPast";
            rBtnPast.Size = new Size(74, 27);
            rBtnPast.TabIndex = 36;
            rBtnPast.TabStop = true;
            rBtnPast.Text = "past";
            rBtnPast.UseVisualStyleBackColor = true;
            rBtnPast.CheckedChanged += rBtnPast_CheckedChanged;
            // 
            // rBtnFuture
            // 
            rBtnFuture.AutoSize = true;
            rBtnFuture.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            rBtnFuture.Location = new Point(718, 165);
            rBtnFuture.Name = "rBtnFuture";
            rBtnFuture.Size = new Size(87, 27);
            rBtnFuture.TabIndex = 37;
            rBtnFuture.TabStop = true;
            rBtnFuture.Text = "future";
            rBtnFuture.UseVisualStyleBackColor = true;
            rBtnFuture.CheckedChanged += rBtnFuture_CheckedChanged;
            // 
            // rBtnAll
            // 
            rBtnAll.AutoSize = true;
            rBtnAll.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            rBtnAll.Location = new Point(845, 165);
            rBtnAll.Name = "rBtnAll";
            rBtnAll.Size = new Size(55, 27);
            rBtnAll.TabIndex = 38;
            rBtnAll.TabStop = true;
            rBtnAll.Text = "all";
            rBtnAll.UseVisualStyleBackColor = true;
            rBtnAll.CheckedChanged += rBtnAll_CheckedChanged;
            // 
            // rBtnCurrent
            // 
            rBtnCurrent.AutoSize = true;
            rBtnCurrent.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            rBtnCurrent.Location = new Point(487, 165);
            rBtnCurrent.Name = "rBtnCurrent";
            rBtnCurrent.Size = new Size(100, 27);
            rBtnCurrent.TabIndex = 39;
            rBtnCurrent.TabStop = true;
            rBtnCurrent.Text = "current";
            rBtnCurrent.UseVisualStyleBackColor = true;
            rBtnCurrent.CheckedChanged += rBtnCurrent_CheckedChanged;
            // 
            // AdminLandingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1386, 835);
            Controls.Add(rBtnCurrent);
            Controls.Add(rBtnAll);
            Controls.Add(rBtnFuture);
            Controls.Add(rBtnPast);
            Controls.Add(label1);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnSubmit);
            Controls.Add(tbDetails);
            Controls.Add(tbTitle);
            Controls.Add(btnCreate);
            Controls.Add(btnDelete);
            Controls.Add(lblEndDate);
            Controls.Add(lblStart);
            Controls.Add(lblDetails);
            Controls.Add(lblTitle);
            Controls.Add(lbAnnouncements);
            Controls.Add(btnEdit);
            Controls.Add(panel1);
            Controls.Add(labelWelcome);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(2, 1, 2, 1);
            Name = "AdminLandingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminLandingPage";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelWelcome;
        private Panel panel1;
        private Button btnLogout;
        private Button btnDepartments;
        private Button btnEmployees;
        private Button btnShifts;
        private Button btnCancelledShifts;
        private Button btnHome;
        private Button btnEdit;
        private ListBox lbAnnouncements;
        private Label lblTitle;
        private Label lblDetails;
        private Label lblStart;
        private Label lblEndDate;
        private Button btnDelete;
        private Button btnCreate;
        private TextBox tbTitle;
        private TextBox tbDetails;
        private Button btnSubmit;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private Label label1;
        private RadioButton rBtnPast;
        private RadioButton rBtnFuture;
        private RadioButton rBtnAll;
        private RadioButton rBtnCurrent;
    }
}