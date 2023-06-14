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
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel1.Controls.Add(this.btnHome);
            this.panel1.Controls.Add(this.btnCancelledShifts);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.btnDepartments);
            this.panel1.Controls.Add(this.btnEmployees);
            this.panel1.Controls.Add(this.btnShifts);
            this.panel1.Location = new System.Drawing.Point(0, 1);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(221, 642);
            this.panel1.TabIndex = 5;
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.Indigo;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(-1, 38);
            this.btnHome.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(224, 72);
            this.btnHome.TabIndex = 19;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = false;
            // 
            // btnCancelledShifts
            // 
            this.btnCancelledShifts.BackColor = System.Drawing.Color.DarkOrange;
            this.btnCancelledShifts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelledShifts.Font = new System.Drawing.Font("Century Gothic", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnCancelledShifts.ForeColor = System.Drawing.Color.White;
            this.btnCancelledShifts.Location = new System.Drawing.Point(-3, 427);
            this.btnCancelledShifts.Name = "btnCancelledShifts";
            this.btnCancelledShifts.Size = new System.Drawing.Size(224, 75);
            this.btnCancelledShifts.TabIndex = 15;
            this.btnCancelledShifts.Text = "Cancelled shifts";
            this.btnCancelledShifts.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.IndianRed;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Century Gothic", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(-3, 523);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(226, 75);
            this.btnLogout.TabIndex = 13;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnDepartments
            // 
            this.btnDepartments.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btnDepartments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDepartments.Font = new System.Drawing.Font("Century Gothic", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnDepartments.ForeColor = System.Drawing.Color.White;
            this.btnDepartments.Location = new System.Drawing.Point(-3, 330);
            this.btnDepartments.Name = "btnDepartments";
            this.btnDepartments.Size = new System.Drawing.Size(226, 75);
            this.btnDepartments.TabIndex = 3;
            this.btnDepartments.Text = "Departments";
            this.btnDepartments.UseVisualStyleBackColor = false;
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
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.Blue;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(366, 494);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(148, 41);
            this.btnEdit.TabIndex = 20;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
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
            this.btnDelete.BackColor = System.Drawing.Color.Red;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(538, 494);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(148, 41);
            this.btnDelete.TabIndex = 26;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(366, 544);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(320, 32);
            this.btnCreate.TabIndex = 27;
            this.btnCreate.Text = "Create Announcement";
            this.btnCreate.UseVisualStyleBackColor = false;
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
            this.btnSubmit.BackColor = System.Drawing.Color.Blue;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(915, 437);
            this.btnSubmit.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(148, 41);
            this.btnSubmit.TabIndex = 32;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Visible = false;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(941, 217);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(219, 23);
            this.dateTimePicker1.TabIndex = 33;
            this.dateTimePicker1.Visible = false;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(941, 260);
            this.dateTimePicker2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(219, 23);
            this.dateTimePicker2.TabIndex = 34;
            this.dateTimePicker2.Visible = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(745, 24);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 35;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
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
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1213, 626);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.tbDetails);
            this.Controls.Add(this.tbTitle);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblEndDate);
            this.Controls.Add(this.lblStart);
            this.Controls.Add(this.lblDetails);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lbAnnouncements);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.labelWelcome);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.Name = "AdminLandingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminLandingPage";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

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
        private Button button1;
        private Label label1;
        private RadioButton rBtnPast;
        private RadioButton rBtnFuture;
        private RadioButton rBtnAll;
        private RadioButton rBtnCurrent;
    }
}