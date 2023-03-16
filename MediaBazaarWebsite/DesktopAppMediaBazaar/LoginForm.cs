namespace DesktopAppMediaBazaar
{
    public partial class LoginForm : Form
    {
		UserController _userController = new UserController();
        public LoginForm()
        {
            InitializeComponent();
			_userController.AddUser(new User("admin1", "123", true));
			_userController.AddUser(new User("admin2", "123", true));
			_userController.AddUser(new User("mgr1", "123", false));
			_userController.AddUser(new User("mgr2", "123", false));

        }

		private void btnLogin_Click(object sender, EventArgs e)
		{
			string _username = txbUsername.Text;
			string _password = txbPassword.Text;
			User _loggedInuser;
			DBHelper dbHelper = new DBHelper();

			_loggedInuser = _userController.Login(_username, _password);
			if (_loggedInuser == null)
			{
				MessageBox.Show("Incorrect login details, try again.");
				return;
			}

			if (_loggedInuser.IsAdmin)
			{
				AdminLandingForm form = new AdminLandingForm(_userController, dbHelper);
				this.Hide();
				form.ShowDialog();
			}
			else if (_loggedInuser.IsAdmin == false)
		{
				ManagerLandingForm form = new ManagerLandingForm(_userController, dbHelper);
				this.Hide();
				form.ShowDialog();
			}
			else { MessageBox.Show("The user exists, but they are neither an admin or a manager."); }


		}
	}
}