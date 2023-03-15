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
	public partial class AdminEmployeesForm : Form
	{
		EmployeeController _employeeController;
		ShiftController _shiftController; 
		public AdminEmployeesForm(EmployeeController employeeController, ShiftController shiftController)
		{
			InitializeComponent();
			_employeeController = employeeController;

			foreach (Employee employee in _employeeController.GetAll())
			{
				lbxEmployees.Items.Add(employee);
			}
			_shiftController = shiftController;
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			AdminAddingEmployeeForm form = new AdminAddingEmployeeForm(_employeeController, _shiftController);
			this.Hide();
			form.ShowDialog();
		}

		private void btnEmployeeDetails_Click(object sender, EventArgs e)
		{
			int _index = lbxEmployees.SelectedIndex;
			Employee _employee = _employeeController.GetAll()[_index];

			AdminEmployeeDetails form = new AdminEmployeeDetails(_employeeController, _employee);
			this.Hide();
			form.ShowDialog();
		}

		private void btnShifts_Click(object sender, EventArgs e)
		{
			AdminShiftsForm form = new AdminShiftsForm(_employeeController, _shiftController);
			this.Hide();
			form.ShowDialog();
		}
	}
}
