using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS
{
    public static class sessionManager
    {
        public static bool IsLoggedIn { get; set; }
        public static string Username { get; set; }
        public static int UserId { get; set; }
        public static string Role { get; set; }
        public static string Email { get; set; }
        public static string FullName { get; set; }
        public static string productID {  get; set; }

        public static bool IsAdmin
        {
            get { return IsLoggedIn && String.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase); }
        }

        public static bool IsEmployee
        {
            get { return IsLoggedIn && String.Equals(Role, "Employee", StringComparison.OrdinalIgnoreCase); }
        }

        public static bool IsCustomer
        {
            get
            {
                if (!IsLoggedIn || UserId < 1 || !String.Equals(Role, "Customer", StringComparison.OrdinalIgnoreCase))
                    return false;
                try
                {
                    using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                    using (SqlCommand command = new SqlCommand("SELECT IsActive FROM dbo.Users WHERE UserId=@id AND UPPER(Role)=N'CUSTOMER'", connection))
                    {
                        command.Parameters.AddWithValue("@id", UserId);
                        connection.Open();
                        object active = command.ExecuteScalar();
                        return active != null && active != DBNull.Value && Convert.ToBoolean(active);
                    }
                }
                catch (Exception) { return false; }
            }
        }

        public static void Clear()
        {
            IsLoggedIn = false;
            UserId = 0;
            Username = null;
            Role = null;
            Email = null;
            FullName = null;
        }
    }
}
