namespace DesktopAppMediaBazaar
{
    public partial class AdminAddingEmployeeForm : Form
    {
        EmployeeController _employeeController;
        DBHelper _dbHelper;
        ShiftController _shiftController;
        public AdminAddingEmployeeForm(EmployeeController employeeController, ShiftController shiftController, DBHelper dbHelper)
        {
            InitializeComponent();
            _employeeController = employeeController;
            _dbHelper = dbHelper;
            _shiftController = shiftController;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string _name = tbxName.Text;
            string _password = tbxPassword.Text;
            string _username = tbxUsername.Text;
            decimal _salary = numUpDownSalary.Value;
            string _email = tbxEmail.Text;
            string _phone = tbxPhone.Text;
            ShiftType _availableShift1;
            ShiftType _availableShift2;

            if (_name.Length == 0 || _password.Length == 0 || _username.Length == 0)
            {
                MessageBox.Show("Name, username and password cannot be empty!");
                return;
            }

			Employee employee = new Employee( _username, _password, _name, _email, _phone, _salary);

			if (cklMorning.Checked == true && cklAfternoon.Checked == true && cklEvening.Checked == true)
            {
                MessageBox.Show("You cannot select more than 2 preferred shifts!");
                return;
            }
            else
            {
                if (cklMorning.Checked == false && cklAfternoon.Checked == false && cklEvening.Checked == false)
                {
                    MessageBox.Show("Please select at least one preferred shift!");
                    return;
                }
                else
                {
                    if (cklMorning.Checked == true)
                    {
                        _availableShift1 = ShiftType.Morning;

                        if (cklAfternoon.Checked == true)
                            _availableShift2 = ShiftType.Afternoon;
                        else
                            if (cklEvening.Checked == true)
                                _availableShift2 = ShiftType.Evening;
                            else
                                _availableShift2 = _availableShift1;
                    }
                    else
                    {
                        if (cklAfternoon.Checked == true)
                        {
                            _availableShift1 = ShiftType.Afternoon;

                            if (cklEvening.Checked == true)
                                _availableShift2 = ShiftType.Evening;
                            else
                                _availableShift2 = _availableShift1;
                        }
                        else
                        {
                            _availableShift1 = ShiftType.Evening;
                            _availableShift2 = _availableShift1;
                        }
                    }
                }
            }

            employee.SetAvailableShifts(_availableShift1,_availableShift2);
            
			//_employeeController.AddEmployee(employee);
            _dbHelper.CreateEmployee(employee);
            MessageBox.Show("Employee has been added successfully");

            AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _shiftController, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _shiftController, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }
    }
}
