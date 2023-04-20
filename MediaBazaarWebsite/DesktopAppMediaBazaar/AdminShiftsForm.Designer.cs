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
            panel1 = new Panel();
            btnEmployees = new Button();
            btnShifts = new Button();
            label1 = new Label();
            monthCalendar1 = new MonthCalendar();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lbxShifts
            // 
            lbxShifts.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lbxShifts.FormattingEnabled = true;
            lbxShifts.ItemHeight = 23;
            lbxShifts.Location = new Point(563, 246);
            lbxShifts.Margin = new Padding(2, 1, 2, 1);
            lbxShifts.Name = "lbxShifts";
            lbxShifts.Size = new Size(390, 211);
            lbxShifts.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(64, 64, 64);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(563, 478);
            btnAdd.Margin = new Padding(2, 1, 2, 1);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(189, 69);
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
            btnDelete.Location = new Point(756, 479);
            btnDelete.Margin = new Padding(2, 1, 2, 1);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(197, 68);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete the selected shift";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.Controls.Add(btnEmployees);
            panel1.Controls.Add(btnShifts);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(253, 856);
            panel1.TabIndex = 9;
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
            btnEmployees.Click += btnEmployees_Click_1;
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
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 19.125F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(860, 49);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(185, 39);
            label1.TabIndex = 3;
            label1.Text = "Shifts Page";
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(995, 246);
            monthCalendar1.Margin = new Padding(10, 12, 10, 12);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 10;
            // 
            // AdminShiftsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1537, 859);
            Controls.Add(monthCalendar1);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(lbxShifts);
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

        private ListBox lbxShifts;
        private Button btnAdd;
        private Button btnDelete;
        private Panel panel1;
        private Button btnEmployees;
        private Button btnShifts;
        private Label label1;
        private MonthCalendar monthCalendar1;
    }
}