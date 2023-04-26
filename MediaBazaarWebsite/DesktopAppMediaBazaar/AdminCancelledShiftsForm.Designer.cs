namespace DesktopAppMediaBazaar
{
    partial class AdminCancelledShiftsForm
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
            panel1 = new Panel();
            btnCancelledShifts = new Button();
            btnLogout = new Button();
            btnDepartments = new Button();
            btnEmployees = new Button();
            btnShifts = new Button();
            label1 = new Label();
            btnReset = new Button();
            lbxCancelledShifts = new ListBox();
            btnCancelledShiftDetails = new Button();
            btnSearch = new Button();
            tbxSearch = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.Controls.Add(btnCancelledShifts);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnDepartments);
            panel1.Controls.Add(btnEmployees);
            panel1.Controls.Add(btnShifts);
            panel1.Location = new Point(2, 1);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(221, 642);
            panel1.TabIndex = 9;
            // 
            // btnCancelledShifts
            // 
            btnCancelledShifts.BackColor = Color.DarkOrange;
            btnCancelledShifts.FlatStyle = FlatStyle.Flat;
            btnCancelledShifts.Font = new Font("Century Gothic", 12.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnCancelledShifts.ForeColor = Color.White;
            btnCancelledShifts.Location = new Point(-3, 423);
            btnCancelledShifts.Name = "btnCancelledShifts";
            btnCancelledShifts.Size = new Size(224, 75);
            btnCancelledShifts.TabIndex = 14;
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(586, 21);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(292, 32);
            label1.TabIndex = 10;
            label1.Text = "Cancelled Shifts Page";
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.IndianRed;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(1012, 98);
            btnReset.Margin = new Padding(2, 1, 2, 1);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(131, 38);
            btnReset.TabIndex = 15;
            btnReset.Text = "Clear";
            btnReset.UseVisualStyleBackColor = false;
            // 
            // lbxCancelledShifts
            // 
            lbxCancelledShifts.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lbxCancelledShifts.FormattingEnabled = true;
            lbxCancelledShifts.ItemHeight = 21;
            lbxCancelledShifts.Location = new Point(306, 142);
            lbxCancelledShifts.Margin = new Padding(2, 1, 2, 1);
            lbxCancelledShifts.Name = "lbxCancelledShifts";
            lbxCancelledShifts.Size = new Size(430, 403);
            lbxCancelledShifts.TabIndex = 14;
            // 
            // btnCancelledShiftDetails
            // 
            btnCancelledShiftDetails.BackColor = Color.FromArgb(64, 64, 64);
            btnCancelledShiftDetails.FlatStyle = FlatStyle.Flat;
            btnCancelledShiftDetails.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnCancelledShiftDetails.ForeColor = Color.White;
            btnCancelledShiftDetails.Location = new Point(848, 169);
            btnCancelledShiftDetails.Margin = new Padding(2, 1, 2, 1);
            btnCancelledShiftDetails.Name = "btnCancelledShiftDetails";
            btnCancelledShiftDetails.Size = new Size(307, 83);
            btnCancelledShiftDetails.TabIndex = 13;
            btnCancelledShiftDetails.Text = "View details of the selected cancelled shift";
            btnCancelledShiftDetails.UseVisualStyleBackColor = false;
            btnCancelledShiftDetails.Click += btnCancelledShiftDetails_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.SeaGreen;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(836, 98);
            btnSearch.Margin = new Padding(2, 1, 2, 1);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(131, 38);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // tbxSearch
            // 
            tbxSearch.Font = new Font("Century Gothic", 13F, FontStyle.Regular, GraphicsUnit.Point);
            tbxSearch.Location = new Point(306, 98);
            tbxSearch.Margin = new Padding(2, 1, 2, 1);
            tbxSearch.Name = "tbxSearch";
            tbxSearch.Size = new Size(430, 29);
            tbxSearch.TabIndex = 11;
            // 
            // AdminCancelledShiftsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1250, 643);
            Controls.Add(btnReset);
            Controls.Add(lbxCancelledShifts);
            Controls.Add(btnCancelledShiftDetails);
            Controls.Add(btnSearch);
            Controls.Add(tbxSearch);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(2, 1, 2, 1);
            Name = "AdminCancelledShiftsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminCancelledShiftsForm";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnLogout;
        private Button btnDepartments;
        private Button btnEmployees;
        private Button btnShifts;
        private Label label1;
        private Button btnReset;
        private ListBox lbxCancelledShifts;
        private Button btnCancelledShiftDetails;
        private Button btnSearch;
        private TextBox tbxSearch;
        private Button btnCancelledShifts;
    }
}