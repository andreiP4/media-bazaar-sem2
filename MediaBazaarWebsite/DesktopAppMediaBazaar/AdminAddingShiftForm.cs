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
    public partial class AdminAddingShiftForm : Form
    {
        EmployeeController _employeeController;
        ShiftController _shiftController;
        DBHelper _dbHelper;
        public AdminAddingShiftForm(EmployeeController empController, ShiftController shiftController, DBHelper dbHelper)
        {
            InitializeComponent();
            _employeeController = empController;
            _shiftController = shiftController;
            _dbHelper = dbHelper;

            foreach (var emp in _employeeController.GetAll())
            {
                cmbEmployees.Items.Add(emp);
            }

            dateTimePicker.Format = DateTimePickerFormat.Short;
            dateTimePicker.Value = DateTime.Today;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int _indexEmployee = cmbEmployees.SelectedIndex;
            Employee _selectedEmployee;
            Shift _newShift = new Shift();
            if (_indexEmployee != -1)
            {
                _selectedEmployee = _employeeController.GetAll()[_indexEmployee];
                _newShift.Employee = _selectedEmployee;
            }
            else
            {
                MessageBox.Show("Invalid employee. You have to select one of the employees to create a shift");
                return;
            }

            if (clbShiftTypes.GetItemCheckState(0) == CheckState.Checked)
            {
                _newShift.ShiftType = ShiftType.Morning;
            }
            if (clbShiftTypes.GetItemCheckState(1) == CheckState.Checked)
            {
                _newShift.ShiftType = ShiftType.Afternoon;
            }
            if (clbShiftTypes.GetItemCheckState(2) == CheckState.Checked)
            {
                _newShift.ShiftType = ShiftType.Evening;
            }
            if (clbShiftTypes.CheckedItems.Count == 2 || clbShiftTypes.CheckedItems.Count == 3)
            {
                MessageBox.Show("It is not possible to select more than one type for the shift!");
                return;
            }
            if (clbShiftTypes.CheckedItems.Count == 0)
            {
                MessageBox.Show("Invalid shift type. You have to select one of the shift types to create a shift.");
                return;
            }


            if (dateTimePicker.Value <= DateTime.Today)
            {
                MessageBox.Show("The datetime is invalid. You cannot select a shift for the past or today.");
                return;
            }
            else
            {
                DateOnly date = DateOnly.FromDateTime(dateTimePicker.Value);
                _newShift.Date = date;
            }

            _shiftController.AddShift(_newShift);
            MessageBox.Show("The shift has been created successfully!");

            AdminShiftsForm form = new AdminShiftsForm(_employeeController, _shiftController, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminShiftsForm form = new AdminShiftsForm(_employeeController, _shiftController, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }
    }
}
