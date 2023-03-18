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
    public partial class ManagerLandingForm : Form
    {
        UserController _userController;
        DBHelper _dbHelper;
        public ManagerLandingForm(UserController userController, DBHelper dbHelper)
        {
            InitializeComponent();
            _userController = userController;
            labelWelcome.Text = "Welcome, " + _userController.LoggedInUser.Username + "!";
            _dbHelper = dbHelper;
        }
    }
}
