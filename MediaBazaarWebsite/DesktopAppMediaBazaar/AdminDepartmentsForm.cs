using ClassLibrary.Controllers;
using ClassLibrary.Classes;
using DataAccessLayer;
using Microsoft.VisualBasic.Logging;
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
    public partial class AdminDepartmentsForm : Form
    {
        DepartmentController _departmentController;
        LoginForm _login;
        public AdminDepartmentsForm(LoginForm login)
        {
            InitializeComponent();
            _login = login;
            _departmentController = new DepartmentController(new DALDepartments());
            foreach (Department department in _departmentController.GetAll())
            {
                lbDepartments.Items.Add(department.Name);
            }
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

        private void btnAddDepartment_Click(object sender, EventArgs e)
        {
            if (tbDepartmentName.Text != string.Empty)
            {
                Department department = new Department(tbDepartmentName.Text);
                _departmentController.Create(department);
                lbDepartments.Items.Add(department.Name);
            }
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
