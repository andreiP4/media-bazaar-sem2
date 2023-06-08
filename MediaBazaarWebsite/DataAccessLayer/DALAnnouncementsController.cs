using ClassLibrary.Classes;
using System.Data.SqlClient;
using ClassLibrary.Classes;
using ClassLibrary.Interfaces;
using ClassLibrary.Controllers;
using DataAccessLayer;
using System.Data;

namespace DataAccessLayer
{
    public class DALAnnouncementsController : IAnnouncementController
    {
        private const string CONNECTION_STRING = "Server = mssqlstud.fhict.local; Database = dbi501708_mbazaar2; User Id = dbi501708_mbazaar2; Password = mediabazaardb2;";
        public bool Create(Announcements announcements)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "INSERT INTO Announcements (Details,Title,StartDate,EndDate) VALUES (@details,@title,@startdate,@enddate)";
                    using (SqlCommand cmd = new SqlCommand(sql,conn))
                    {
                        cmd.Parameters.AddWithValue("@details", announcements.Details);
                        cmd.Parameters.AddWithValue("@title", announcements.Title);
                        cmd.Parameters.AddWithValue("@startdate", announcements.StartDate.ToDateTime(TimeOnly.MinValue));
                        cmd.Parameters.AddWithValue("@enddate", announcements.EndDate.ToDateTime(TimeOnly.MinValue));
                        conn.Open();
                        int result = cmd.ExecuteNonQuery();
                        if (result < 0)
                            return false;
                    }
                }
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public bool Delete(Announcements announcements)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "DELETE FROM Announcements WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", announcements.Id);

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

        public Announcements[] GetAll()
        {
            try
            {
                List<Announcements> announcements = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                string sql = "SELECT * FROM Announcements";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        DateTime startDate = reader.GetDateTime("StartDate");
                        DateTime endDate = reader.GetDateTime("EndDate");
                        DateOnly startDateOnly = new DateOnly(startDate.Year, startDate.Month, startDate.Day);
                        DateOnly endDateOnly = new DateOnly(endDate.Year, endDate.Month, endDate.Day);

                        announcements.Add(new Announcements
                        {
                            Id = reader.GetInt32("Id"),
                            Details = reader.GetString("Details"),
                            Title = reader.GetString("Title"),
                            StartDate = startDateOnly,
                            EndDate = endDateOnly
                        });
                    }
                }
                return announcements.ToArray();
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public Announcements GetById(int id)
        {
            try
            {
                Announcements announcements = null;
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Announcements WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if(reader.Read())
                        {
                            DateTime startDate = reader.GetDateTime("StartDate");
                            DateTime endDate = reader.GetDateTime("EndDate");
                            DateOnly startDateOnly = new DateOnly(startDate.Year, startDate.Month, startDate.Day);
                            DateOnly endDateOnly = new DateOnly(endDate.Year, endDate.Month, endDate.Day);
                            announcements = new Announcements
                            {
                                Id=reader.GetInt32("Id"),
                                Details = reader.GetString("Details"),
                                Title = reader.GetString("Title"),
                                StartDate = startDateOnly,
                                EndDate = endDateOnly
                            };
                        }
                    }
                }
                return announcements;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public bool Update(Announcements announcements)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                string sql = "UPDATE Announcements SET Details = @details, Title = @title, StartDate = @startdate, EndDate = @enddate WHERE Id = @id";
                using (SqlCommand cmd = new SqlCommand(sql,conn))
                {
                    cmd.Parameters.AddWithValue("@id", announcements.Id);
                    cmd.Parameters.AddWithValue("@details",announcements.Details);
                    cmd.Parameters.AddWithValue("@title",announcements.Title);
                    cmd.Parameters.AddWithValue("@startdate",announcements.StartDate);
                    cmd.Parameters.AddWithValue("@enddate",announcements.EndDate);
                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    if(result < 0)
                    {
                        return false;
                    }
                }

                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }
    }
    
}

