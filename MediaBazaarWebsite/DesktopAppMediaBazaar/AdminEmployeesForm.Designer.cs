namespace DesktopAppMediaBazaar
{
    partial class AdminEmployeesForm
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
            tbxSearch = new TextBox();
            btnSearch = new Button();
            btnEmployeeDetails = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            lbxEmployees = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(350, 9);
            label1.Name = "label1";
            label1.Size = new Size(396, 68);
            label1.TabIndex = 0;
            label1.Text = "Employees Page";
            // 
            // tbxSearch
            // 
            tbxSearch.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            tbxSearch.Location = new Point(173, 95);
            tbxSearch.Name = "tbxSearch";
            tbxSearch.Size = new Size(607, 47);
            tbxSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(786, 95);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(150, 47);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnEmployeeDetails
            // 
            btnEmployeeDetails.Location = new Point(674, 194);
            btnEmployeeDetails.Name = "btnEmployeeDetails";
            btnEmployeeDetails.Size = new Size(343, 112);
            btnEmployeeDetails.TabIndex = 3;
            btnEmployeeDetails.Text = "View details of the selected employee";
            btnEmployeeDetails.UseVisualStyleBackColor = true;
            btnEmployeeDetails.Click += btnEmployeeDetails_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(674, 329);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(343, 118);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete selected employee";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(674, 474);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(343, 108);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add a new employee";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lbxEmployees
            // 
            lbxEmployees.FormattingEnabled = true;
            lbxEmployees.ItemHeight = 32;
            lbxEmployees.Location = new Point(83, 194);
            lbxEmployees.Name = "lbxEmployees";
            lbxEmployees.Size = new Size(555, 388);
            lbxEmployees.TabIndex = 6;
            // 
            // AdminEmployeesForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1076, 626);
            Controls.Add(lbxEmployees);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnEmployeeDetails);
            Controls.Add(btnSearch);
            Controls.Add(tbxSearch);
            Controls.Add(label1);
            Name = "AdminEmployeesForm";
            Text = "AdminEmployeesForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbxSearch;
        private Button btnSearch;
        private Button btnEmployeeDetails;
        private Button btnDelete;
        private Button btnAdd;
        private ListBox lbxEmployees;
    }
}