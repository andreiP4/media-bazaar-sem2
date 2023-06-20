using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using DataAccessLayer;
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
    public partial class CreateAnnouncementForm : Form
    {
        public AnnouncemetsController AnnouncementsController { get; private set; } = new(new DALAnnouncementsController());
        Employee _loggedInEmployee;
        public CreateAnnouncementForm(Employee loggedInEmployee)
        {
            InitializeComponent();
            _loggedInEmployee = loggedInEmployee;
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_loggedInEmployee);
            this.Hide();
            form.ShowDialog();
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



        private void btnSend_Click(object sender, EventArgs e)
        {
            string title = tbTitle.Text;
            string details = tbDetails.Text;
            DateOnly startDate = DateOnly.FromDateTime(dateTimePicker1.Value);
            DateOnly endDate = DateOnly.FromDateTime(dateTimePicker2.Value);
            if(startDate < DateOnly.FromDateTime(DateTime.Today) || endDate < DateOnly.FromDateTime(DateTime.Today))
            {
                MessageBox.Show("Cannot create announcement in the past");
                return;
            }
            else
            {
                Announcements announcements = new Announcements(title, details,startDate,endDate);
                if (AnnouncementsController.CreateAnnouncement(announcements))
                {
                    MessageBox.Show("Announcement created");
                    return;
                }
                else
                {
                    MessageBox.Show("Error creating announcement");
                return;
                }
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            AdminLandingForm form = new AdminLandingForm(_loggedInEmployee);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void buttonVacations_Click(object sender, EventArgs e)
        {
            AdminVacationsForm form = new AdminVacationsForm(_loggedInEmployee);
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

		private void btnBack_Click(object sender, EventArgs e)
		{
            AdminLandingForm form = new(_loggedInEmployee);
            this.Hide();
            form.ShowDialog();
            this.Close();
		}
	}
}
