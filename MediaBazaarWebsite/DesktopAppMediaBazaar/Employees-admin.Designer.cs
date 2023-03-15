namespace DesktopAppMediaBazaar
{
    partial class Employees_admin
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
            btnSearch = new Button();
            tbSearch = new TextBox();
            lbEmpl = new ListBox();
            btnHome = new Button();
            label1 = new Label();
            btnShifts = new Button();
            btnSchedule = new Button();
            btnEmp = new Button();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(552, 91);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(72, 27);
            btnSearch.TabIndex = 30;
            btnSearch.Text = "search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // tbSearch
            // 
            tbSearch.Location = new Point(177, 91);
            tbSearch.Name = "tbSearch";
            tbSearch.Size = new Size(369, 27);
            tbSearch.TabIndex = 29;
            // 
            // lbEmpl
            // 
            lbEmpl.FormattingEnabled = true;
            lbEmpl.ItemHeight = 20;
            lbEmpl.Location = new Point(177, 208);
            lbEmpl.Name = "lbEmpl";
            lbEmpl.Size = new Size(447, 204);
            lbEmpl.TabIndex = 27;
            // 
            // btnHome
            // 
            btnHome.Location = new Point(118, 24);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(145, 44);
            btnHome.TabIndex = 35;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 36);
            label1.Name = "label1";
            label1.Size = new Size(40, 20);
            label1.TabIndex = 34;
            label1.Text = "logo";
            // 
            // btnShifts
            // 
            btnShifts.Location = new Point(571, 24);
            btnShifts.Name = "btnShifts";
            btnShifts.Size = new Size(145, 44);
            btnShifts.TabIndex = 33;
            btnShifts.Text = "Shifts";
            btnShifts.UseVisualStyleBackColor = true;
            // 
            // btnSchedule
            // 
            btnSchedule.Location = new Point(420, 24);
            btnSchedule.Name = "btnSchedule";
            btnSchedule.Size = new Size(145, 44);
            btnSchedule.TabIndex = 32;
            btnSchedule.Text = "Schedule";
            btnSchedule.UseVisualStyleBackColor = true;
            // 
            // btnEmp
            // 
            btnEmp.Location = new Point(269, 24);
            btnEmp.Name = "btnEmp";
            btnEmp.Size = new Size(145, 44);
            btnEmp.TabIndex = 31;
            btnEmp.Text = "Employees";
            btnEmp.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(269, 140);
            button1.Name = "button1";
            button1.Size = new Size(133, 53);
            button1.TabIndex = 36;
            button1.Text = "Add Employee";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(413, 140);
            button2.Name = "button2";
            button2.Size = new Size(133, 53);
            button2.TabIndex = 37;
            button2.Text = "Remove Employee";
            button2.UseVisualStyleBackColor = true;
            // 
            // Employees_admin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btnHome);
            Controls.Add(label1);
            Controls.Add(btnShifts);
            Controls.Add(btnSchedule);
            Controls.Add(btnEmp);
            Controls.Add(btnSearch);
            Controls.Add(tbSearch);
            Controls.Add(lbEmpl);
            Name = "Employees_admin";
            Text = "Employees - Admin View";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSearch;
        private TextBox tbSearch;
        private ListBox lbEmpl;
        private Button btnHome;
        private Label label1;
        private Button btnShifts;
        private Button btnSchedule;
        private Button btnEmp;
        private Button button1;
        private Button button2;
    }
}