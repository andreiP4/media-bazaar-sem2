namespace DesktopAppMediaBazaar
{
    partial class StockPage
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
            btnHome = new Button();
            label1 = new Label();
            btnStock = new Button();
            btnEmp = new Button();
            btnSearch = new Button();
            tbSearch = new TextBox();
            label2 = new Label();
            listBox1 = new ListBox();
            listBox2 = new ListBox();
            listBox3 = new ListBox();
            SuspendLayout();
            // 
            // btnHome
            // 
            btnHome.Location = new Point(504, 22);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(145, 44);
            btnHome.TabIndex = 22;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(143, 34);
            label1.Name = "label1";
            label1.Size = new Size(40, 20);
            label1.TabIndex = 21;
            label1.Text = "logo";
            // 
            // btnStock
            // 
            btnStock.Location = new Point(202, 22);
            btnStock.Name = "btnStock";
            btnStock.Size = new Size(145, 44);
            btnStock.TabIndex = 20;
            btnStock.Text = "Stock";
            btnStock.UseVisualStyleBackColor = true;
            // 
            // btnEmp
            // 
            btnEmp.Location = new Point(353, 22);
            btnEmp.Name = "btnEmp";
            btnEmp.Size = new Size(145, 44);
            btnEmp.TabIndex = 19;
            btnEmp.Text = "Employees";
            btnEmp.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(577, 103);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(72, 27);
            btnSearch.TabIndex = 24;
            btnSearch.Text = "search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // tbSearch
            // 
            tbSearch.Location = new Point(202, 103);
            tbSearch.Name = "tbSearch";
            tbSearch.Size = new Size(369, 27);
            tbSearch.TabIndex = 23;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(364, 150);
            label2.Name = "label2";
            label2.Size = new Size(119, 20);
            label2.TabIndex = 25;
            label2.Text = "Restock requests";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 20;
            listBox1.Location = new Point(228, 194);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(115, 144);
            listBox1.TabIndex = 26;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 20;
            listBox2.Location = new Point(364, 194);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(115, 144);
            listBox2.TabIndex = 27;
            // 
            // listBox3
            // 
            listBox3.FormattingEnabled = true;
            listBox3.ItemHeight = 20;
            listBox3.Location = new Point(500, 194);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(115, 144);
            listBox3.TabIndex = 28;
            // 
            // StockPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBox3);
            Controls.Add(listBox2);
            Controls.Add(listBox1);
            Controls.Add(label2);
            Controls.Add(btnSearch);
            Controls.Add(tbSearch);
            Controls.Add(btnHome);
            Controls.Add(label1);
            Controls.Add(btnStock);
            Controls.Add(btnEmp);
            Name = "StockPage";
            Text = "Stock - Manager View";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnHome;
        private Label label1;
        private Button btnStock;
        private Button btnEmp;
        private Button btnSearch;
        private TextBox tbSearch;
        private Label label2;
        private ListBox listBox1;
        private ListBox listBox2;
        private ListBox listBox3;
    }
}