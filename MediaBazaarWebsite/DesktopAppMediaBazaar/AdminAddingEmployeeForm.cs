namespace DesktopAppMediaBazaar
{
    public partial class AdminAddingEmployeeForm : Form
    {
        EmployeeController _employeeController;
        DBHelper _dbHelper;
        private static int _employeeId = 0;
        public AdminAddingEmployeeForm(EmployeeController employeeController, DBHelper dbHelper)
        {
            InitializeComponent();
            _employeeController = employeeController;
            _dbHelper = dbHelper;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string _name = tbxName.Text;
            string _password = tbxPassword.Text;
            string _username = tbxUsername.Text;
            decimal _salary = numUpDownSalary.Value;
            string _email = tbxEmail.Text;
            string _phone = tbxPhone.Text;

            if (_name.Length == 0 || _password.Length == 0 || _username.Length == 0)
            {
                MessageBox.Show("Name, username and password cannot be empty!");
                return;
            }

            Employee employee = new Employee(_employeeId, _username, _password, _name);
            _employeeId++;
            
            if (cklMorning.Checked == true && cklAfternoon.Checked == true && cklEvening.Checked == true)
            {
                MessageBox.Show("You cannot select more than 2 preferred shifts!");
                return;
            }
            else
            {
                if (cklMorning.Checked)
                {
                    employee.AddAvailableTime(ShiftType.Morning);
                }
                if (cklAfternoon.Checked)
                {
                    employee.AddAvailableTime(ShiftType.Afternoon);
                }
                if (cklEvening.Checked)
                {
                    employee.AddAvailableTime(ShiftType.Evening);
                }
            }

			if (_salary != 0)
			{
				employee.Salary = _salary;
			}
			if (_email.Length != 0)
			{
				employee.Email = _email;
			}
			if (_phone.Length != 0)
			{
				employee.Phone = _phone;
			}

			_employeeController.AddEmployee(employee);
            _dbHelper.CreateEmployee(employee);
            MessageBox.Show("Employee has been added successfully");

            AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }
    }
}
