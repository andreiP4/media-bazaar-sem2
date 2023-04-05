using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Security.Cryptography;
using ClassLibrary.Classes;
using ClassLibrary.Controllers;

namespace ClassLibrary.DBHelpers
{
    public class DBHelper
    {
        private const string CONNECTION_STRING = "Server = mssqlstud.fhict.local; Database = dbi501708_mbazaar; User Id = dbi501708_mbazaar; Password = mediabazaardb;";

        public bool CreateEmployee(Employee employee)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "INSERT INTO Employee (Username, Password, Name, Email, Phone, AvailableShift1, AvailableShift2, ProfilePicture, Salary, HireDate) VALUES (@username, @password, @name, @email, @phone, @availableShift1, @availableShift2, @profilepicture, @salary, @hiredate)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", employee.Username);
                        cmd.Parameters.AddWithValue("@password", employee.Password);
                        cmd.Parameters.AddWithValue("@name", employee.Name);
                        cmd.Parameters.AddWithValue("@email", employee.Email);
                        cmd.Parameters.AddWithValue("@phone", employee.Phone);
                        cmd.Parameters.AddWithValue("@availableShift1", employee.AvailableShift1.ToString());
                        cmd.Parameters.AddWithValue("@availableShift2", employee.AvailableShift2.ToString());
                        cmd.Parameters.AddWithValue("@profilepicture", "https://upload.wikimedia.org/wikipedia/commons/2/2c/Default_pfp.svg");
                        cmd.Parameters.AddWithValue("@salary", employee.Salary);
                        cmd.Parameters.AddWithValue("@hiredate", employee.HireDate);

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result < 0) return false;
                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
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

                        while (dr.Read())
                        {
                            ShiftType shift1, shift2;
                            Enum.TryParse(dr[6].ToString(), true, out shift1);
                            Enum.TryParse(dr[7].ToString(), true, out shift2);

                            employees.Add(new Employee(Convert.ToInt32(dr[0]), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), Convert.ToDecimal(dr[9]), shift1, shift2, Convert.ToDateTime(dr[10])));
                        }
                    }

                }
                return employees.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public bool UpdateEmployee(Employee employee)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "UPDATE Employee SET Username = @username, Password = @password, Name = @name, Email = @email, Phone = @phone, AvailableShift1 = @availableShift1, AvailableShift2 = @availableShift2, ProfilePicture = @profilepicture, Salary = @salary, HireDate = @hiredate WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", employee.Id);
                        cmd.Parameters.AddWithValue("@username", employee.Username);
                        cmd.Parameters.AddWithValue("@password", employee.Password);
                        cmd.Parameters.AddWithValue("@name", employee.Name);
                        cmd.Parameters.AddWithValue("@email", employee.Email);
                        cmd.Parameters.AddWithValue("@phone", employee.Phone);
                        cmd.Parameters.AddWithValue("@availableShift1", employee.AvailableShift1.ToString());
                        cmd.Parameters.AddWithValue("@availableShift2", employee.AvailableShift2.ToString());
                        cmd.Parameters.AddWithValue("@profilepicture", "https://upload.wikimedia.org/wikipedia/commons/2/2c/Default_pfp.svg");
                        cmd.Parameters.AddWithValue("@salary", employee.Salary);
                        cmd.Parameters.AddWithValue("@hiredate", employee.HireDate);

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result < 0) return false;
                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeleteEmployee(Employee employee)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "DELETE FROM Employee WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", employee.Id);

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result < 0) return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }



        public bool CreateShift(Shift shift)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "INSERT INTO Shift (EmployeeId, Date, ShiftType) VALUES (@employeeid, @date, @shiftType)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@employeeid", shift.Employee.Id);
                        cmd.Parameters.AddWithValue("@date", shift.Date);
                        cmd.Parameters.AddWithValue("@shiftType", shift.ShiftType.ToString());

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result < 0) return false;
                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public Shift[] ReadShifts(EmployeeController employeeController)
        {
            try
            {
                List<Shift> shifts = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Shift";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            ShiftType shift;
                            Enum.TryParse(dr[3].ToString(), true, out shift);
                            Shift newShift = new Shift(Convert.ToInt32(dr[0]), Convert.ToInt32(dr[1]), Convert.ToDateTime(dr[2]), shift);
                            newShift.SetEmployee(employeeController.Get(Convert.ToInt32(dr[1])));
                            shifts.Add(newShift);
                        }
                    }

                }
                return shifts.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool DeleteShift(Shift shift)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "DELETE FROM Shift WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", shift.Id);

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result < 0) return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
