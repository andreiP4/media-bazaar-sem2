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
            btnViewDetails = new Button();
            btnDelete = new Button();
            btnEmployees = new Button();
            SuspendLayout();
            // 
            // lbxShifts
            // 
            lbxShifts.FormattingEnabled = true;
            lbxShifts.ItemHeight = 32;
            lbxShifts.Location = new Point(63, 150);
            lbxShifts.Name = "lbxShifts";
            lbxShifts.Size = new Size(637, 356);
            lbxShifts.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(763, 150);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(305, 99);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add a new Shift";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnViewDetails
            // 
            btnViewDetails.Location = new Point(763, 284);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(305, 90);
            btnViewDetails.TabIndex = 2;
            btnViewDetails.Text = "View details fo the selected shift";
            btnViewDetails.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(763, 409);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(305, 97);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete the selected shift";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnEmployees
            // 
            btnEmployees.Location = new Point(26, 12);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(167, 62);
            btnEmployees.TabIndex = 4;
            btnEmployees.Text = "Employees";
            btnEmployees.UseVisualStyleBackColor = true;
            btnEmployees.Click += btnEmployees_Click;
            // 
            // AdminShiftsForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1101, 553);
            Controls.Add(btnEmployees);
            Controls.Add(btnDelete);
            Controls.Add(btnViewDetails);
            Controls.Add(btnAdd);
            Controls.Add(lbxShifts);
            Name = "AdminShiftsForm";
            Text = "AdminShiftsForm";
            ResumeLayout(false);
        }

        #endregion

        private ListBox lbxShifts;
        private Button btnAdd;
        private Button btnViewDetails;
        private Button btnDelete;
        private Button btnEmployees;
    }
}