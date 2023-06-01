using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using DataAccessLayer;

namespace DesktopAppMediaBazaar
{
    public partial class AdminLandingForm : Form
    {
        private Employee _loggedInEmployee;
        private Announcements _announcements = null;
        public AnnouncemetsController AnnouncementsController { get; private set; } = new(new DALAnnouncementsController());

        public AdminLandingForm(Employee loggedInEmployee)
        {
            InitializeComponent();
            _loggedInEmployee = loggedInEmployee;
            labelWelcome.Text = "Welcome, " + _loggedInEmployee.Username + "!";
            foreach (Announcements announcements in AnnouncementsController.GetAll())
            {
                lbAnnouncements.Items.Add(announcements.ToString());
            }
        }

        private void AdminLandingForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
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

        private void btnCancelledShifts_Click(object sender, EventArgs e)
        {
            AdminCancelledShiftsForm form = new AdminCancelledShiftsForm(_loggedInEmployee);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _loggedInEmployee = null;
            LoginForm form = new LoginForm();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            AdminLandingForm form = new AdminLandingForm(_loggedInEmployee);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void btnCreateAnnouncements_Click(object sender, EventArgs e)
        {
            CreateAnnouncementForm form = new CreateAnnouncementForm(_loggedInEmployee);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelWelcome.Visible = false;
            lblTitle.Visible = false;
            lblDetails.Visible = false;
            lblStart.Visible = false;
            lblEndDate.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
            int id = lbAnnouncements.SelectedIndex;
            if (id != -1)
            {
                string[] split = lbAnnouncements.SelectedItem.ToString().Split(new char[] { ':' });
                int announcementId = Convert.ToInt32(split[0]);
                _announcements = AnnouncementsController.GetById(announcementId);
                lblTitle.Text = "Title: " + _announcements.Title;
                lblDetails.Text = "Details: " + _announcements.Details;
                lblStart.Text = "Start Date: " + _announcements.StartDate.ToString();
                lblEndDate.Text = "End Date: " + _announcements.EndDate.ToString();

                lblTitle.Visible = true;
                lblDetails.Visible = true;
                lblStart.Visible = true;
                lblEndDate.Visible = true;
                btnEdit.Visible = true;
                btnDelete.Visible = true;
            }
            else
            {
                MessageBox.Show("Please select an item from the list!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }
    }
}
