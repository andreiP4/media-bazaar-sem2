using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibrary;

namespace DesktopAppMediaBazaar
{
    public partial class ManagerLandingForm : Form
    {
        UserController _userController;
        DBHelper _dbHelper;
        LoginForm _login;

        public ManagerLandingForm(LoginForm login, DBHelper dbHelper)
        {
            InitializeComponent();
            _login = login;
            _userController = _login.UserController;
            labelWelcome.Text = "Welcome, " + _userController.LoggedInUser.Username + "!";
            _dbHelper = dbHelper;
        }

		private void ManagerLandingForm_FormClosing(object sender, FormClosingEventArgs e)
		{
            _login.Close();
		}
	}
}
