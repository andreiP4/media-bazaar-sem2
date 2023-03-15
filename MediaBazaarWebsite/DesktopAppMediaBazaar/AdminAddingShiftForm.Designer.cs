namespace DesktopAppMediaBazaar
{
    partial class AdminAddingShiftForm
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
            cmbEmployees = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            clbShiftTypes = new CheckedListBox();
            btnBack = new Button();
            btnAdd = new Button();
            dateTimePicker = new DateTimePicker();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(323, 20);
            label1.Name = "label1";
            label1.Size = new Size(384, 68);
            label1.TabIndex = 0;
            label1.Text = "Add a new Shift";
            // 
            // cmbEmployees
            // 
            cmbEmployees.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmployees.FormattingEnabled = true;
            cmbEmployees.Location = new Point(290, 131);
            cmbEmployees.Name = "cmbEmployees";
            cmbEmployees.Size = new Size(242, 40);
            cmbEmployees.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(131, 134);
            label2.Name = "label2";
            label2.Size = new Size(134, 32);
            label2.TabIndex = 2;
            label2.Text = "Employee*:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(131, 293);
            label3.Name = "label3";
            label3.Size = new Size(132, 32);
            label3.TabIndex = 3;
            label3.Text = "Shift type*:";
            // 
            // clbShiftTypes
            // 
            clbShiftTypes.FormattingEnabled = true;
            clbShiftTypes.Items.AddRange(new object[] { "morning(9am - 12pm)", "afternoon(1pm - 4pm)", "evening(5pm - 9pm)" });
            clbShiftTypes.Location = new Point(289, 293);
            clbShiftTypes.Name = "clbShiftTypes";
            clbShiftTypes.Size = new Size(288, 112);
            clbShiftTypes.TabIndex = 5;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(156, 447);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(325, 94);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(566, 447);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(305, 94);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add a shift";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dateTimePicker
            // 
            dateTimePicker.Location = new Point(321, 207);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(335, 39);
            dateTimePicker.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(131, 212);
            label4.Name = "label4";
            label4.Size = new Size(184, 32);
            label4.TabIndex = 9;
            label4.Text = "Day of the shift:";
            // 
            // AdminAddingShiftForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1061, 578);
            Controls.Add(label4);
            Controls.Add(dateTimePicker);
            Controls.Add(btnAdd);
            Controls.Add(btnBack);
            Controls.Add(clbShiftTypes);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbEmployees);
            Controls.Add(label1);
            Name = "AdminAddingShiftForm";
            Text = "AdminAddShiftForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbEmployees;
        private Label label2;
        private Label label3;
        private CheckedListBox clbShiftTypes;
        private Button btnBack;
        private Button btnAdd;
        private DateTimePicker dateTimePicker;
        private Label label4;
    }
}