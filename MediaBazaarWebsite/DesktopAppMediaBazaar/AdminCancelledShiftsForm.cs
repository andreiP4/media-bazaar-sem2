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
        public CancelledShiftController CancelledShiftController { get; private set; } = new(new DALCancelledShiftController());
        Employee _loggedInEmployee;

		public AdminCancelledShiftsForm(Employee loggedInEmployee)
		{
			InitializeComponent();
			_loggedInEmployee = loggedInEmployee;

			foreach (CancelledShift cancelledShift in CancelledShiftController.GetAll())
			{
				lbxCancelledShifts.Items.Add(cancelledShift.GetShortToString());
			}
		}

		private void btnCancelledShifts_Click(object sender, EventArgs e)
		{
			AdminCancelledShiftsForm form = new AdminCancelledShiftsForm(_loggedInEmployee);
			this.Hide();
			form.ShowDialog();
			this.Close();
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
			int index = lbxCancelledShifts.SelectedIndex;
			if(index == -1)
			{
				MessageBox.Show("No shift was selected.");
				return;
			}
			MessageBox.Show(CancelledShiftController.GetAll()[index].ToString());
			lbxCancelledShifts.SelectedIndex = -1;

		}

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _loggedInEmployee = null;
            LoginForm form = new LoginForm();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }
    }
}
