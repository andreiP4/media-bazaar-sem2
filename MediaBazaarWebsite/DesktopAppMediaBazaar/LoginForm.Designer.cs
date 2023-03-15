namespace DesktopAppMediaBazaar
{
<<<<<<< HEAD:MediaBazaarWebsite/DesktopAppMediaBazaar/LoginForm.Designer.cs
    partial class LoginForm
=======
    partial class employees_mngr
>>>>>>> bc861f5bcddb81a0eae148564b2473fe8b70eabf:MediaBazaarWebsite/DesktopAppMediaBazaar/Form1.Designer.cs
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
<<<<<<< HEAD:MediaBazaarWebsite/DesktopAppMediaBazaar/LoginForm.Designer.cs
			this.SuspendLayout();
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Name = "Form1";
			this.Text = "Form1";
			this.ResumeLayout(false);

=======
            btnHome = new Button();
            label1 = new Label();
            btnStock = new Button();
            btnEmp = new Button();
            lbEmpl = new ListBox();
            label2 = new Label();
            btnSearch = new Button();
            tbSearch = new TextBox();
            SuspendLayout();
            // 
            // btnHome
            // 
            btnHome.Location = new Point(346, 21);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(145, 44);
            btnHome.TabIndex = 18;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(139, 33);
            label1.Name = "label1";
            label1.Size = new Size(40, 20);
            label1.TabIndex = 17;
            label1.Text = "logo";
            // 
            // btnStock
            // 
            btnStock.Location = new Point(497, 21);
            btnStock.Name = "btnStock";
            btnStock.Size = new Size(145, 44);
            btnStock.TabIndex = 16;
            btnStock.Text = "Stock";
            btnStock.UseVisualStyleBackColor = true;
            // 
            // btnEmp
            // 
            btnEmp.Location = new Point(195, 21);
            btnEmp.Name = "btnEmp";
            btnEmp.Size = new Size(145, 44);
            btnEmp.TabIndex = 15;
            btnEmp.Text = "Employees";
            btnEmp.UseVisualStyleBackColor = true;
            // 
            // lbEmpl
            // 
            lbEmpl.FormattingEnabled = true;
            lbEmpl.ItemHeight = 20;
            lbEmpl.Location = new Point(195, 176);
            lbEmpl.Name = "lbEmpl";
            lbEmpl.Size = new Size(447, 204);
            lbEmpl.TabIndex = 19;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(195, 153);
            label2.Name = "label2";
            label2.Size = new Size(128, 20);
            label2.TabIndex = 22;
            label2.Text = "List of employees:";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(570, 112);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(72, 27);
            btnSearch.TabIndex = 26;
            btnSearch.Text = "search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // tbSearch
            // 
            tbSearch.Location = new Point(195, 112);
            tbSearch.Name = "tbSearch";
            tbSearch.Size = new Size(369, 27);
            tbSearch.TabIndex = 25;
            // 
            // employees_mngr
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSearch);
            Controls.Add(tbSearch);
            Controls.Add(label2);
            Controls.Add(lbEmpl);
            Controls.Add(btnHome);
            Controls.Add(label1);
            Controls.Add(btnStock);
            Controls.Add(btnEmp);
            Name = "employees_mngr";
            Text = "Employees - Manager view";
            ResumeLayout(false);
            PerformLayout();
>>>>>>> bc861f5bcddb81a0eae148564b2473fe8b70eabf:MediaBazaarWebsite/DesktopAppMediaBazaar/Form1.Designer.cs
        }

        #endregion

        private Button btnHome;
        private Label label1;
        private Button btnStock;
        private Button btnEmp;
        private ListBox lbEmpl;
        private Label label2;
        private Button btnSearch;
        private TextBox tbSearch;
    }
}