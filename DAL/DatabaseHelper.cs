using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace DreamStay.DAL
{
    public class DatabaseHelper
    {
        public static string ConnStr
        {
            get { return ConfigurationManager.ConnectionStrings["DreamStayConn"].ConnectionString; }
        }

        public static string HashPassword(string password, string username)
        {
            string pepper = "DreamStaySecretPepper2026";
            string saltedPass = password + username + pepper;
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPass));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static bool IsRoomAvailable(string roomId, DateTime startDate, DateTime endDate)
        {
            string sql = @"SELECT COUNT(*) FROM bookings 
                           WHERE room_id = @roomId 
                             AND status <> 'Cancelled' 
                             AND NOT (checkout_date <= @startDate OR checkin_date >= @endDate)";
            SqlParameter[] p = {
                new SqlParameter("@roomId", roomId),
                new SqlParameter("@startDate", startDate.Date),
                new SqlParameter("@endDate", endDate.Date)
            };
            int count = Convert.ToInt32(ExecuteScalar(sql, p));
            return count == 0;
        }

        public static void EnsureCustomerProfile(string username, string fullName, string email, string phone)
        {
            string checkSql = "SELECT COUNT(*) FROM customers WHERE customer_id = @cid";
            int exists = Convert.ToInt32(ExecuteScalar(checkSql, new[] { new SqlParameter("@cid", username) }));
            if (exists == 0)
            {
                string insertSql = @"INSERT INTO customers (customer_id, full_name, email, phone_number, city, total_spending)
                                     VALUES (@cid, @name, @mail, @phone, N'Hạ Long', 0)";
                ExecuteNonQuery(insertSql, new[] {
                    new SqlParameter("@cid", username),
                    new SqlParameter("@name", fullName),
                    new SqlParameter("@mail", (object)email ?? ""),
                    new SqlParameter("@phone", (object)phone ?? "")
                });
            }
        }

        public static void LogAction(string username, string actionType, string tableName, string recordId, string oldData = null, string newData = null, string hotelId = null)
        {
            string sql = @"INSERT INTO system_logs (timestamp, username, action_type, table_name, record_id, old_data, new_data, hotel_id)
                           VALUES (GETDATE(), @u, @act, @tbl, @rid, @old, @new, @hid)";
            SqlParameter[] p = {
                new SqlParameter("@u", (object)username ?? "system"),
                new SqlParameter("@act", actionType),
                new SqlParameter("@tbl", tableName),
                new SqlParameter("@rid", recordId),
                new SqlParameter("@old", (object)oldData ?? DBNull.Value),
                new SqlParameter("@new", (object)newData ?? DBNull.Value),
                new SqlParameter("@hid", (object)hotelId ?? DBNull.Value)
            };
            ExecuteNonQuery(sql, p);
        }

        public static List<string> GetColumnNames(string tableName)
        {
            List<string> cols = new List<string>();
            DataTable dt = ExecuteQuery($"SELECT TOP 1 * FROM [{tableName}]");
            foreach (DataColumn col in dt.Columns)
            {
                cols.Add(col.ColumnName);
            }
            return cols;
        }
    }
}