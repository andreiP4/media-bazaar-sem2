using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopAppMediaBazaar
{
    public partial class AdminCancelledShiftsForm : Form
    {
        public CancelledShiftController CancelledShiftController { get; private set; } = new (new DALCancelledShiftController());
        Employee _loggedInEmployee;
        List<Panel> panels = new List<Panel>();
        public AdminCancelledShiftsForm(Employee loggedInEmployee)
        {
            InitializeComponent();
            _loggedInEmployee = loggedInEmployee; 

            foreach (CancelledShift cancelledShift in CancelledShiftController.GetAll())
            {
                Panel panel = new Panel();
                panel.Name = cancelledShift.ToString();
                Label lblCancelledShift = new Label();
                //lblEmployee.AutoSize = true;
                lblCancelledShift.Text = cancelledShift.GetShortToString();
                lblCancelledShift.Size = new Size(370, 200);
                panel.Size = new Size(380, 270);
                panel.MaximumSize = new Size(400, 270);
                panel.Controls.Add(lblCancelledShift);
                panel.BackColor = Color.LightGray;
                panel.Visible = true;

                Button btnView = new Button();
                btnView.Name = "btn" + cancelledShift.Id;
                btnView.Text = "View";
                btnView.Size = new Size(350, 50);
                btnView.BackColor = Color.FromArgb(64, 64, 64);
                btnView.FlatStyle = FlatStyle.Flat;
                btnView.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point);
                btnView.ForeColor = Color.White;
                btnView.Margin = new Padding(2, 1, 2, 1);

                panel.Controls.Add(btnView);

                panels.Add(panel);

                //lbxCancelledShifts.Items.Add(cancelledShift.GetShortToString());
            }

            foreach (Panel panel in panels)
            {
                flowLayoutPanelCancelledShifts.Controls.Add(panel);
            }
        }

        private void btnCancelledShifts_Click(object sender, EventArgs e)
        {

        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_loggedInEmployee);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void btnShifts_Click(object sender, EventArgs e)
        {
            AdminShiftsForm form = new AdminShiftsForm(_loggedInEmployee);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void btnDepartments_Click(object sender, EventArgs e)
        {
            AdminDepartmentsForm form = new AdminDepartmentsForm(_loggedInEmployee);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void btnCancelledShiftDetails_Click(object sender, EventArgs e)
        {
            //int index = lbxCancelledShifts.SelectedIndex;
            //if (index == -1)
            //{
            //	MessageBox.Show("No shift was selected.");
            //	return;
            //}
            //MessageBox.Show(_login.CancelledShiftController.GetAll()[index].ToString());
            //lbxCancelledShifts.SelectedIndex = -1;

        }
    }
}
