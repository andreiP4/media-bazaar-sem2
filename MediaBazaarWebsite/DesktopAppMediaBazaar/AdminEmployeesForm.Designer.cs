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
			this.label1 = new System.Windows.Forms.Label();
			this.tbxSearch = new System.Windows.Forms.TextBox();
			this.btnSearch = new System.Windows.Forms.Button();
			this.btnEmployeeDetails = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnAdd = new System.Windows.Forms.Button();
			this.lbxEmployees = new System.Windows.Forms.ListBox();
			this.btnReset = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label1.Location = new System.Drawing.Point(215, 6);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(251, 45);
			this.label1.TabIndex = 0;
			this.label1.Text = "Employees Page";
			// 
			// tbxSearch
			// 
			this.tbxSearch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.tbxSearch.Location = new System.Drawing.Point(51, 59);
			this.tbxSearch.Margin = new System.Windows.Forms.Padding(2);
			this.tbxSearch.Name = "tbxSearch";
			this.tbxSearch.Size = new System.Drawing.Size(343, 32);
			this.tbxSearch.TabIndex = 1;
			// 
			// btnSearch
			// 
			this.btnSearch.Location = new System.Drawing.Point(415, 62);
			this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(103, 29);
			this.btnSearch.TabIndex = 2;
			this.btnSearch.Text = "Search";
			this.btnSearch.UseVisualStyleBackColor = true;
			this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
			// 
			// btnEmployeeDetails
			// 
			this.btnEmployeeDetails.Location = new System.Drawing.Point(415, 121);
			this.btnEmployeeDetails.Margin = new System.Windows.Forms.Padding(2);
			this.btnEmployeeDetails.Name = "btnEmployeeDetails";
			this.btnEmployeeDetails.Size = new System.Drawing.Size(211, 70);
			this.btnEmployeeDetails.TabIndex = 3;
			this.btnEmployeeDetails.Text = "View details of the selected employee";
			this.btnEmployeeDetails.UseVisualStyleBackColor = true;
			this.btnEmployeeDetails.Click += new System.EventHandler(this.btnEmployeeDetails_Click);
			// 
			// btnDelete
			// 
			this.btnDelete.Location = new System.Drawing.Point(415, 206);
			this.btnDelete.Margin = new System.Windows.Forms.Padding(2);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(211, 74);
			this.btnDelete.TabIndex = 4;
			this.btnDelete.Text = "Delete selected employee";
			this.btnDelete.UseVisualStyleBackColor = true;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnAdd
			// 
			this.btnAdd.Location = new System.Drawing.Point(415, 296);
			this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(211, 68);
			this.btnAdd.TabIndex = 5;
			this.btnAdd.Text = "Add a new employee";
			this.btnAdd.UseVisualStyleBackColor = true;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// lbxEmployees
			// 
			this.lbxEmployees.FormattingEnabled = true;
			this.lbxEmployees.ItemHeight = 20;
			this.lbxEmployees.Location = new System.Drawing.Point(51, 121);
			this.lbxEmployees.Margin = new System.Windows.Forms.Padding(2);
			this.lbxEmployees.Name = "lbxEmployees";
			this.lbxEmployees.Size = new System.Drawing.Size(343, 244);
			this.lbxEmployees.TabIndex = 6;
			// 
			// btnReset
			// 
			this.btnReset.Location = new System.Drawing.Point(523, 62);
			this.btnReset.Margin = new System.Windows.Forms.Padding(2);
			this.btnReset.Name = "btnReset";
			this.btnReset.Size = new System.Drawing.Size(103, 29);
			this.btnReset.TabIndex = 7;
			this.btnReset.Text = "Clear";
			this.btnReset.UseVisualStyleBackColor = true;
			this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
			// 
			// AdminEmployeesForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(662, 391);
			this.Controls.Add(this.btnReset);
			this.Controls.Add(this.lbxEmployees);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnEmployeeDetails);
			this.Controls.Add(this.btnSearch);
			this.Controls.Add(this.tbxSearch);
			this.Controls.Add(this.label1);
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "AdminEmployeesForm";
			this.Text = "AdminEmployeesForm";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private Label label1;
        private TextBox tbxSearch;
        private Button btnSearch;
        private Button btnEmployeeDetails;
        private Button btnDelete;
        private Button btnAdd;
        private ListBox lbxEmployees;
		private Button btnReset;
	}
}