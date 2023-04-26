using ClassLibrary.Classes;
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
        LoginForm _login;
        public AdminCancelledShiftsForm(LoginForm login)
        {
            InitializeComponent();
            _login = login;

            foreach (CancelledShift cancelledShift in _login.CancelledShiftController.GetAll())
            {
                lbxCancelledShifts.Items.Add(cancelledShift.GetShortToString());
            }
        }

        private void btnCancelledShifts_Click(object sender, EventArgs e)
        {

        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_login);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void btnShifts_Click(object sender, EventArgs e)
        {
            AdminShiftsForm form = new AdminShiftsForm(_login);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void btnDepartments_Click(object sender, EventArgs e)
        {
            AdminDepartmentsForm form = new AdminDepartmentsForm(_login);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void btnCancelledShiftDetails_Click(object sender, EventArgs e)
        {
            int index = lbxCancelledShifts.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("No shift was selected.");
                return;
            }
            MessageBox.Show(_login.CancelledShiftController.GetAll()[index].ToString());
            lbxCancelledShifts.SelectedIndex = -1;

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm form = new LoginForm();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }
    }
}
