using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;

namespace DesktopAppMediaBazaar
{
    public partial class AdminShiftsForm : Form
    {
        EmployeeController _employeeController;
        ShiftController _shiftController;
        LoginForm _login;

        public AdminShiftsForm(LoginForm login)
        {
            InitializeComponent();
            _login = login;
            _employeeController = _login.EmployeeController;
            _shiftController = _login.ShiftController;

            lbxShifts.Items.Clear();
            foreach (var shift in _shiftController.GetAll())
            {
                lbxShifts.Items.Add(shift);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AdminAddingShiftForm form = new AdminAddingShiftForm(_login);
            this.Hide();
            form.ShowDialog();
        }

        private void btnEmployees_Click_1(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_login);
            this.Hide();
            form.ShowDialog();
        }

        private void AdminShiftsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _login.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lbxShifts.SelectedIndex != -1)
            {
                string[] split = lbxShifts.SelectedItem.ToString().Split(new char[] { ':' });

                int _index = Convert.ToInt32(split[0]);

                Shift _shift = _shiftController.GetById(_index);
                _shiftController.DeleteShift(_shift);
                lbxShifts.Items.Clear();
                foreach (Shift shift in _shiftController.GetAll())
                    lbxShifts.Items.Add(shift.ToString());
            }
            else MessageBox.Show("Please select an employee!");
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

        private void btnCancelledShifts_Click(object sender, EventArgs e)
        {
            AdminCancelledShiftsForm form = new AdminCancelledShiftsForm(_login);
            this.Hide();
            form.ShowDialog();
            this.Close();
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
