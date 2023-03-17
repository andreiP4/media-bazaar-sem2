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
		DBHelper _dbHelper;
		public AdminEmployeesForm(EmployeeController employeeController, ShiftController shiftController, DBHelper dbHelper)
		{
			InitializeComponent();
			_employeeController = employeeController;
			_shiftController = shiftController;
			_dbHelper = dbHelper;

			_employeeController.ClearEmployees();
			foreach (Employee employee in _dbHelper.ReadEmployees())
			{
				lbxEmployees.Items.Add(employee.ToString());
				_employeeController.AddEmployee(employee);
			}
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			AdminAddingEmployeeForm form = new AdminAddingEmployeeForm(_employeeController, _shiftController, _dbHelper);
			this.Hide();
			form.ShowDialog();
		}

		private void btnEmployeeDetails_Click(object sender, EventArgs e)
		{
			if (lbxEmployees.SelectedIndex != -1)
			{
				string[] split = lbxEmployees.SelectedItem.ToString().Split(new char[] { ':' });

				int _index = Convert.ToInt32(split[0]);

				Employee _employee = _employeeController.Get(_index);

				AdminEmployeeDetails form = new AdminEmployeeDetails(_employeeController, _employee, _dbHelper);
				this.Hide();
				form.ShowDialog();
			}
			else MessageBox.Show("Please select an item!");

		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			int index = lbxEmployees.SelectedIndex;
			_employeeController._employees.RemoveAt(index);
			lbxEmployees.Items.Clear();
			foreach (Employee employee in _employeeController.GetAll())
				lbxEmployees.Items.Add(employee.ToString());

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

		private void btnShifts_Click(object sender, EventArgs e)
		{
			AdminShiftsForm form = new AdminShiftsForm(_employeeController, _shiftController, _dbHelper);
			this.Hide();
			form.ShowDialog();
		}

	}
}

