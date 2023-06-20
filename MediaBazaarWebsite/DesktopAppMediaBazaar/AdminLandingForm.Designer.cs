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
			this.btnEdit = new System.Windows.Forms.Button();
			this.lbAnnouncements = new System.Windows.Forms.ListBox();
			this.lblTitle = new System.Windows.Forms.Label();
			this.lblDetails = new System.Windows.Forms.Label();
			this.lblStart = new System.Windows.Forms.Label();
			this.lblEndDate = new System.Windows.Forms.Label();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnCreate = new System.Windows.Forms.Button();
			this.tbTitle = new System.Windows.Forms.TextBox();
			this.tbDetails = new System.Windows.Forms.TextBox();
			this.btnSubmit = new System.Windows.Forms.Button();
			this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
			this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
			this.label1 = new System.Windows.Forms.Label();
			this.rBtnPast = new System.Windows.Forms.RadioButton();
			this.rBtnFuture = new System.Windows.Forms.RadioButton();
			this.rBtnAll = new System.Windows.Forms.RadioButton();
			this.rBtnCurrent = new System.Windows.Forms.RadioButton();
			this.panel1 = new System.Windows.Forms.Panel();
			this.buttonVacations = new System.Windows.Forms.Button();
			this.btnHome = new System.Windows.Forms.Button();
			this.btnCancelledShifts = new System.Windows.Forms.Button();
			this.btnLogout = new System.Windows.Forms.Button();
			this.btnDepartments = new System.Windows.Forms.Button();
			this.btnEmployees = new System.Windows.Forms.Button();
			this.btnShifts = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.buttonCancel = new System.Windows.Forms.Button();
			this.label3 = new System.Windows.Forms.Label();
			this.radioButtonPast = new System.Windows.Forms.RadioButton();
			this.radioButtonCurrent = new System.Windows.Forms.RadioButton();
			this.radioButtonAll = new System.Windows.Forms.RadioButton();
			this.radioButtonFuture = new System.Windows.Forms.RadioButton();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// labelWelcome
			// 
			this.labelWelcome.AutoSize = true;
			this.labelWelcome.Font = new System.Drawing.Font("Century Gothic", 19.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.labelWelcome.Location = new System.Drawing.Point(343, 52);
			this.labelWelcome.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.labelWelcome.Name = "labelWelcome";
			this.labelWelcome.Size = new System.Drawing.Size(202, 32);
			this.labelWelcome.TabIndex = 0;
			this.labelWelcome.Text = "labelWelcome";
			// 
			// btnEdit
			// 
			this.btnEdit.BackColor = System.Drawing.Color.Blue;
			this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnEdit.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.btnEdit.ForeColor = System.Drawing.Color.White;
			this.btnEdit.Location = new System.Drawing.Point(343, 560);
			this.btnEdit.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.btnEdit.Name = "btnEdit";
			this.btnEdit.Size = new System.Drawing.Size(148, 41);
			this.btnEdit.TabIndex = 20;
			this.btnEdit.Text = "Edit";
			this.btnEdit.UseVisualStyleBackColor = false;
			this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
			// 
			// lbAnnouncements
			// 
			this.lbAnnouncements.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.lbAnnouncements.FormattingEnabled = true;
			this.lbAnnouncements.ItemHeight = 21;
			this.lbAnnouncements.Location = new System.Drawing.Point(343, 263);
			this.lbAnnouncements.Name = "lbAnnouncements";
			this.lbAnnouncements.Size = new System.Drawing.Size(557, 277);
			this.lbAnnouncements.TabIndex = 21;
			this.lbAnnouncements.Click += new System.EventHandler(this.listBox1_SelectedIndexChanged);
			// 
			// lblTitle
			// 
			this.lblTitle.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.lblTitle.Location = new System.Drawing.Point(937, 263);
			this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(574, 22);
			this.lblTitle.TabIndex = 22;
			this.lblTitle.Text = "Title:";
			this.lblTitle.Visible = false;
			// 
			// lblDetails
			// 
			this.lblDetails.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.lblDetails.Location = new System.Drawing.Point(937, 314);
			this.lblDetails.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblDetails.Name = "lblDetails";
			this.lblDetails.Size = new System.Drawing.Size(574, 86);
			this.lblDetails.TabIndex = 23;
			this.lblDetails.Text = "Details:";
			this.lblDetails.Visible = false;
			// 
			// lblStart
			// 
			this.lblStart.AutoSize = true;
			this.lblStart.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.lblStart.Location = new System.Drawing.Point(937, 406);
			this.lblStart.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblStart.Name = "lblStart";
			this.lblStart.Size = new System.Drawing.Size(108, 22);
			this.lblStart.TabIndex = 24;
			this.lblStart.Text = "Start Date:";
			this.lblStart.Visible = false;
			// 
			// lblEndDate
			// 
			this.lblEndDate.AutoSize = true;
			this.lblEndDate.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.lblEndDate.Location = new System.Drawing.Point(937, 460);
			this.lblEndDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblEndDate.Name = "lblEndDate";
			this.lblEndDate.Size = new System.Drawing.Size(101, 22);
			this.lblEndDate.TabIndex = 25;
			this.lblEndDate.Text = "End Date:";
			this.lblEndDate.Visible = false;
			// 
			// btnDelete
			// 
			this.btnDelete.BackColor = System.Drawing.Color.Red;
			this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDelete.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.btnDelete.ForeColor = System.Drawing.Color.White;
			this.btnDelete.Location = new System.Drawing.Point(515, 560);
			this.btnDelete.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(148, 41);
			this.btnDelete.TabIndex = 26;
			this.btnDelete.Text = "Delete";
			this.btnDelete.UseVisualStyleBackColor = false;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnCreate
			// 
			this.btnCreate.BackColor = System.Drawing.Color.DarkSlateGray;
			this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnCreate.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.btnCreate.ForeColor = System.Drawing.Color.White;
			this.btnCreate.Location = new System.Drawing.Point(343, 610);
			this.btnCreate.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.btnCreate.Name = "btnCreate";
			this.btnCreate.Size = new System.Drawing.Size(320, 32);
			this.btnCreate.TabIndex = 27;
			this.btnCreate.Text = "Create Announcement";
			this.btnCreate.UseVisualStyleBackColor = false;
			this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
			// 
			// tbTitle
			// 
			this.tbTitle.Location = new System.Drawing.Point(1049, 262);
			this.tbTitle.Name = "tbTitle";
			this.tbTitle.Size = new System.Drawing.Size(250, 23);
			this.tbTitle.TabIndex = 28;
			this.tbTitle.Visible = false;
			// 
			// tbDetails
			// 
			this.tbDetails.Location = new System.Drawing.Point(1049, 313);
			this.tbDetails.Multiline = true;
			this.tbDetails.Name = "tbDetails";
			this.tbDetails.Size = new System.Drawing.Size(250, 87);
			this.tbDetails.TabIndex = 29;
			this.tbDetails.Visible = false;
			// 
			// btnSubmit
			// 
			this.btnSubmit.BackColor = System.Drawing.Color.Blue;
			this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSubmit.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.btnSubmit.ForeColor = System.Drawing.Color.White;
			this.btnSubmit.Location = new System.Drawing.Point(937, 499);
			this.btnSubmit.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.btnSubmit.Name = "btnSubmit";
			this.btnSubmit.Size = new System.Drawing.Size(148, 41);
			this.btnSubmit.TabIndex = 32;
			this.btnSubmit.Text = "Submit";
			this.btnSubmit.UseVisualStyleBackColor = false;
			this.btnSubmit.Visible = false;
			this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
			// 
			// dateTimePicker1
			// 
			this.dateTimePicker1.Location = new System.Drawing.Point(1049, 405);
			this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.dateTimePicker1.Name = "dateTimePicker1";
			this.dateTimePicker1.Size = new System.Drawing.Size(250, 23);
			this.dateTimePicker1.TabIndex = 33;
			this.dateTimePicker1.Visible = false;
			// 
			// dateTimePicker2
			// 
			this.dateTimePicker2.Location = new System.Drawing.Point(1049, 459);
			this.dateTimePicker2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.dateTimePicker2.Name = "dateTimePicker2";
			this.dateTimePicker2.Size = new System.Drawing.Size(250, 23);
			this.dateTimePicker2.TabIndex = 34;
			this.dateTimePicker2.Visible = false;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.Location = new System.Drawing.Point(343, 165);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(138, 23);
			this.label1.TabIndex = 35;
			this.label1.Text = "Filter by time:";
			// 
			// rBtnPast
			// 
			this.rBtnPast.AutoSize = true;
			this.rBtnPast.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.rBtnPast.Location = new System.Drawing.Point(615, 165);
			this.rBtnPast.Name = "rBtnPast";
			this.rBtnPast.Size = new System.Drawing.Size(74, 27);
			this.rBtnPast.TabIndex = 36;
			this.rBtnPast.TabStop = true;
			this.rBtnPast.Text = "past";
			this.rBtnPast.UseVisualStyleBackColor = true;
			// 
			// rBtnFuture
			// 
			this.rBtnFuture.AutoSize = true;
			this.rBtnFuture.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.rBtnFuture.Location = new System.Drawing.Point(718, 165);
			this.rBtnFuture.Name = "rBtnFuture";
			this.rBtnFuture.Size = new System.Drawing.Size(87, 27);
			this.rBtnFuture.TabIndex = 37;
			this.rBtnFuture.TabStop = true;
			this.rBtnFuture.Text = "future";
			this.rBtnFuture.UseVisualStyleBackColor = true;
			// 
			// rBtnAll
			// 
			this.rBtnAll.AutoSize = true;
			this.rBtnAll.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.rBtnAll.Location = new System.Drawing.Point(300, 300);
			this.rBtnAll.Name = "rBtnAll";
			this.rBtnAll.Size = new System.Drawing.Size(55, 27);
			this.rBtnAll.TabIndex = 38;
			this.rBtnAll.TabStop = true;
			this.rBtnAll.Text = "all";
			this.rBtnAll.UseVisualStyleBackColor = true;
			// 
			// rBtnCurrent
			// 
			this.rBtnCurrent.AutoSize = true;
			this.rBtnCurrent.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.rBtnCurrent.Location = new System.Drawing.Point(487, 165);
			this.rBtnCurrent.Name = "rBtnCurrent";
			this.rBtnCurrent.Size = new System.Drawing.Size(100, 27);
			this.rBtnCurrent.TabIndex = 39;
			this.rBtnCurrent.TabStop = true;
			this.rBtnCurrent.Text = "current";
			this.rBtnCurrent.UseVisualStyleBackColor = true;
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.panel1.Controls.Add(this.buttonVacations);
			this.panel1.Controls.Add(this.btnHome);
			this.panel1.Controls.Add(this.btnCancelledShifts);
			this.panel1.Controls.Add(this.btnLogout);
			this.panel1.Controls.Add(this.btnDepartments);
			this.panel1.Controls.Add(this.btnEmployees);
			this.panel1.Controls.Add(this.btnShifts);
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Margin = new System.Windows.Forms.Padding(0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(250, 865);
			this.panel1.TabIndex = 35;
			// 
			// buttonVacations
			// 
			this.buttonVacations.BackColor = System.Drawing.Color.Goldenrod;
			this.buttonVacations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonVacations.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.buttonVacations.ForeColor = System.Drawing.Color.White;
			this.buttonVacations.Location = new System.Drawing.Point(6, 470);
			this.buttonVacations.Name = "buttonVacations";
			this.buttonVacations.Size = new System.Drawing.Size(238, 70);
			this.buttonVacations.TabIndex = 19;
			this.buttonVacations.Text = "Vacations";
			this.buttonVacations.UseVisualStyleBackColor = false;
			this.buttonVacations.Click += new System.EventHandler(this.buttonVacations_Click);
			// 
			// btnHome
			// 
			this.btnHome.BackColor = System.Drawing.Color.Indigo;
			this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnHome.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnHome.ForeColor = System.Drawing.Color.White;
			this.btnHome.Location = new System.Drawing.Point(6, 20);
			this.btnHome.Name = "btnHome";
			this.btnHome.Size = new System.Drawing.Size(238, 70);
			this.btnHome.TabIndex = 18;
			this.btnHome.Text = "Announcements";
			this.btnHome.UseVisualStyleBackColor = false;
			// 
			// btnCancelledShifts
			// 
			this.btnCancelledShifts.BackColor = System.Drawing.Color.YellowGreen;
			this.btnCancelledShifts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnCancelledShifts.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnCancelledShifts.ForeColor = System.Drawing.Color.White;
			this.btnCancelledShifts.Location = new System.Drawing.Point(6, 380);
			this.btnCancelledShifts.Name = "btnCancelledShifts";
			this.btnCancelledShifts.Size = new System.Drawing.Size(238, 70);
			this.btnCancelledShifts.TabIndex = 15;
			this.btnCancelledShifts.Text = "Cancelled shifts";
			this.btnCancelledShifts.UseVisualStyleBackColor = false;
			this.btnCancelledShifts.Click += new System.EventHandler(this.btnCancelledShifts_Click);
			// 
			// btnLogout
			// 
			this.btnLogout.BackColor = System.Drawing.Color.IndianRed;
			this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnLogout.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnLogout.ForeColor = System.Drawing.Color.White;
			this.btnLogout.Location = new System.Drawing.Point(6, 775);
			this.btnLogout.Name = "btnLogout";
			this.btnLogout.Size = new System.Drawing.Size(238, 70);
			this.btnLogout.TabIndex = 13;
			this.btnLogout.Text = "Log out";
			this.btnLogout.UseVisualStyleBackColor = false;
			this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
			// 
			// btnDepartments
			// 
			this.btnDepartments.BackColor = System.Drawing.Color.LightSeaGreen;
			this.btnDepartments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDepartments.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnDepartments.ForeColor = System.Drawing.Color.White;
			this.btnDepartments.Location = new System.Drawing.Point(6, 200);
			this.btnDepartments.Name = "btnDepartments";
			this.btnDepartments.Size = new System.Drawing.Size(238, 70);
			this.btnDepartments.TabIndex = 3;
			this.btnDepartments.Text = "Departments";
			this.btnDepartments.UseVisualStyleBackColor = false;
			this.btnDepartments.Click += new System.EventHandler(this.btnDepartments_Click);
			// 
			// btnEmployees
			// 
			this.btnEmployees.BackColor = System.Drawing.Color.RoyalBlue;
			this.btnEmployees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnEmployees.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnEmployees.ForeColor = System.Drawing.Color.White;
			this.btnEmployees.Location = new System.Drawing.Point(6, 110);
			this.btnEmployees.Name = "btnEmployees";
			this.btnEmployees.Size = new System.Drawing.Size(238, 70);
			this.btnEmployees.TabIndex = 1;
			this.btnEmployees.Text = "Employees";
			this.btnEmployees.UseVisualStyleBackColor = false;
			this.btnEmployees.Click += new System.EventHandler(this.btnEmployees_Click);
			// 
			// btnShifts
			// 
			this.btnShifts.BackColor = System.Drawing.Color.MediumSeaGreen;
			this.btnShifts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnShifts.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.btnShifts.ForeColor = System.Drawing.Color.White;
			this.btnShifts.Location = new System.Drawing.Point(6, 290);
			this.btnShifts.Name = "btnShifts";
			this.btnShifts.Size = new System.Drawing.Size(238, 70);
			this.btnShifts.TabIndex = 2;
			this.btnShifts.Text = "Shifts";
			this.btnShifts.UseVisualStyleBackColor = false;
			this.btnShifts.Click += new System.EventHandler(this.btnShifts_Click);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label2.Location = new System.Drawing.Point(343, 127);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(187, 24);
			this.label2.TabIndex = 36;
			this.label2.Text = "Announcements:";
			// 
			// buttonCancel
			// 
			this.buttonCancel.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
			this.buttonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonCancel.Font = new System.Drawing.Font("Century Gothic", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.buttonCancel.ForeColor = System.Drawing.Color.Black;
			this.buttonCancel.Location = new System.Drawing.Point(1151, 499);
			this.buttonCancel.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
			this.buttonCancel.Name = "buttonCancel";
			this.buttonCancel.Size = new System.Drawing.Size(148, 41);
			this.buttonCancel.TabIndex = 37;
			this.buttonCancel.Text = "Cancel";
			this.buttonCancel.UseVisualStyleBackColor = false;
			this.buttonCancel.Visible = false;
			this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label3.Location = new System.Drawing.Point(343, 189);
			this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(134, 22);
			this.label3.TabIndex = 38;
			this.label3.Text = "Filter by date:";
			// 
			// radioButtonPast
			// 
			this.radioButtonPast.AutoSize = true;
			this.radioButtonPast.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.radioButtonPast.Location = new System.Drawing.Point(343, 219);
			this.radioButtonPast.Name = "radioButtonPast";
			this.radioButtonPast.Size = new System.Drawing.Size(66, 26);
			this.radioButtonPast.TabIndex = 39;
			this.radioButtonPast.TabStop = true;
			this.radioButtonPast.Text = "Past";
			this.radioButtonPast.UseVisualStyleBackColor = true;
			this.radioButtonPast.CheckedChanged += new System.EventHandler(this.rBtnPast_CheckedChanged);
			// 
			// radioButtonCurrent
			// 
			this.radioButtonCurrent.AutoSize = true;
			this.radioButtonCurrent.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.radioButtonCurrent.Location = new System.Drawing.Point(415, 219);
			this.radioButtonCurrent.Name = "radioButtonCurrent";
			this.radioButtonCurrent.Size = new System.Drawing.Size(98, 26);
			this.radioButtonCurrent.TabIndex = 40;
			this.radioButtonCurrent.TabStop = true;
			this.radioButtonCurrent.Text = "Current";
			this.radioButtonCurrent.UseVisualStyleBackColor = true;
			this.radioButtonCurrent.CheckedChanged += new System.EventHandler(this.rBtnCurrent_CheckedChanged);
			// 
			// radioButtonAll
			// 
			this.radioButtonAll.AutoSize = true;
			this.radioButtonAll.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.radioButtonAll.Location = new System.Drawing.Point(611, 219);
			this.radioButtonAll.Name = "radioButtonAll";
			this.radioButtonAll.Size = new System.Drawing.Size(49, 26);
			this.radioButtonAll.TabIndex = 42;
			this.radioButtonAll.TabStop = true;
			this.radioButtonAll.Text = "All";
			this.radioButtonAll.UseVisualStyleBackColor = true;
			this.radioButtonAll.CheckedChanged += new System.EventHandler(this.rBtnAll_CheckedChanged);
			// 
			// radioButtonFuture
			// 
			this.radioButtonFuture.AutoSize = true;
			this.radioButtonFuture.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.radioButtonFuture.Location = new System.Drawing.Point(519, 219);
			this.radioButtonFuture.Name = "radioButtonFuture";
			this.radioButtonFuture.Size = new System.Drawing.Size(86, 26);
			this.radioButtonFuture.TabIndex = 41;
			this.radioButtonFuture.TabStop = true;
			this.radioButtonFuture.Text = "Future";
			this.radioButtonFuture.UseVisualStyleBackColor = true;
			this.radioButtonFuture.CheckedChanged += new System.EventHandler(this.rBtnFuture_CheckedChanged);
			// 
			// AdminLandingForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1584, 861);
			this.Controls.Add(this.radioButtonAll);
			this.Controls.Add(this.radioButtonFuture);
			this.Controls.Add(this.radioButtonCurrent);
			this.Controls.Add(this.radioButtonPast);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.buttonCancel);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.panel1);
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
        private Panel panel1;
        private Button buttonVacations;
        private Button btnHome;
        private Button btnCancelledShifts;
        private Button btnLogout;
        private Button btnDepartments;
        private Button btnEmployees;
        private Button btnShifts;
		private Label label2;
		private Button buttonCancel;
		private Label label3;
		private RadioButton radioButtonPast;
		private RadioButton radioButtonCurrent;
		private RadioButton radioButtonAll;
		private RadioButton radioButtonFuture;
	}
}