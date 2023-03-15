using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DesktopAppMediaBazaar
{
	public class DBHelper
	{
		private const string CONNECTION_STRING = "Server = mssqlstud.fhict.local; Database = dbi501708_mbazaar; User Id = dbi501708_mbazaar; Password = mediabazaardb;";
		
		public void CreateEmployee(Employee employee)
		{
			try
			{
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "INSERT INTO Employee (Id, Username, Password, Name, Email, Phone, ProfilePicture, Salary, HireDate, Role) VALUES (@id, @username, @password, @name, @email, @phone, @profilepicture, @salary, @registrationdate, @role)";

					using (SqlCommand cmd = new SqlCommand(sql, conn)) 
					{
						cmd.Parameters.AddWithValue("@id", employee.Id);
						cmd.Parameters.AddWithValue("@username", employee.Username);
						cmd.Parameters.AddWithValue("@password", employee.Password);
						cmd.Parameters.AddWithValue("@name", employee.Name);
						cmd.Parameters.AddWithValue("@email", employee.Email);
						cmd.Parameters.AddWithValue("@phone", employee.Phone);
						cmd.Parameters.AddWithValue("@profilepicture", "https://upload.wikimedia.org/wikipedia/commons/2/2c/Default_pfp.svg");
						cmd.Parameters.AddWithValue("@salary", employee.Salary);
						cmd.Parameters.AddWithValue("@registrationdate", employee.HireDate);
						cmd.Parameters.AddWithValue("@role", "Employee");

						conn.Open();
						int result = cmd.ExecuteNonQuery();

						if (result < 0) MessageBox.Show("Error inserting data into database");
					}	

				}

			}
			catch(Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		public Employee[] ReadEmployees()
		{
			try
			{
				List<Employee> employees = new();
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "SELECT * FROM Employee";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						conn.Open();
						SqlDataReader dr = cmd.ExecuteReader();

						while(dr.Read())
						{
							employees.Add(new Employee(Convert.ToInt32(dr[0]), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), Convert.ToDecimal(dr[4]), (ShiftType)dr[5], (ShiftType)dr[6]));
						}
					}

				}
				return employees.ToArray();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
				return null;
			}
		}
	}
}
