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
    public partial class AdminShiftsForm : Form
    {
        EmployeeController _employeeController;
        ShiftController _shiftController;
        DBHelper _dbHelper;
        public AdminShiftsForm(EmployeeController empController, ShiftController shiftController, DBHelper dbHelper)
        {
            InitializeComponent();
            _employeeController = empController;
            _shiftController = shiftController;
            _dbHelper = dbHelper;

            foreach (var shift in _shiftController.GetAll())
            {
                lbxShifts.Items.Add(shift);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AdminAddingShiftForm form = new AdminAddingShiftForm(_employeeController, _shiftController, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _shiftController, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }
    }
}
