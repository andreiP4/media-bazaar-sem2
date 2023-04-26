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

    public partial class AdminEmployeesForm : Form
    {
        EmployeeController _employeeController;
        ShiftController _shiftController;
        LoginForm _login;
        public AdminEmployeesForm(LoginForm login)
        {
            InitializeComponent();
            _login = login;
            _employeeController = _login.EmployeeController;
            _shiftController = _login.ShiftController;

            //_employeeController.ClearEmployees();
            foreach (Employee employee in _employeeController.GetAll())
            {
                lbxEmployees.Items.Add(employee.ToString());
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AdminAddingEmployeeForm form = new AdminAddingEmployeeForm(_login);
            this.Hide();
            form.ShowDialog();
        }

        private void btnEmployeeDetails_Click(object sender, EventArgs e)
        {
            if (lbxEmployees.SelectedIndex != -1)
            {
                string[] split = lbxEmployees.SelectedItem.ToString().Split(new char[] { ':' });

                int _index = Convert.ToInt32(split[0]);

                Employee _employee = _employeeController.GetById(_index);

                AdminEmployeeDetails form = new AdminEmployeeDetails(_login, _employee);
                this.Hide();
                form.ShowDialog();
            }
            else MessageBox.Show("Please select an employee!");

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lbxEmployees.SelectedIndex != -1)
            {
                string[] split = lbxEmployees.SelectedItem.ToString().Split(new char[] { ':' });

                int _index = Convert.ToInt32(split[0]);

                Employee _employee = _employeeController.GetById(_index);
                _employeeController.RemoveEmployee(_employee);
                lbxEmployees.Items.Clear();
                foreach (Employee employee in _employeeController.GetAll())
                    lbxEmployees.Items.Add(employee.ToString());
            }
            else MessageBox.Show("Please select an employee!");


        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lbxEmployees.Items.Clear();
            foreach (Employee employee in _employeeController.GetAll())
            {
                if (employee.ToString().ToLower().Contains(tbxSearch.Text.ToLower()))
                    lbxEmployees.Items.Add(employee.ToString());
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            tbxSearch.Text = string.Empty;
            lbxEmployees.Items.Clear();
            foreach (Employee employee in _employeeController.GetAll())
            {
                lbxEmployees.Items.Add(employee.ToString());
            }
        }


        private void AdminEmployeesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _login.Close();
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

