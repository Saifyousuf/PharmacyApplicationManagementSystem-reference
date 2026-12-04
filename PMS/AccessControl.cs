using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PMS
{
    internal static class AccessControl
    {
        public static bool GuardAdminForm(Form form)
        {
            return GuardRole(form, "Admin");
        }

        public static bool GuardRole(Form form, string requiredRole)
        {
            bool allowed = sessionManager.IsLoggedIn && String.Equals(sessionManager.Role, requiredRole, StringComparison.OrdinalIgnoreCase);
            string reason = "This page is available to " + requiredRole + " accounts only.";
            if (allowed)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                    using (SqlCommand command = new SqlCommand("SELECT IsActive FROM dbo.Users WHERE UserId=@id AND UPPER(Role)=UPPER(@role)", connection))
                    {
                        command.Parameters.AddWithValue("@id", sessionManager.UserId);
                        command.Parameters.AddWithValue("@role", requiredRole);
                        connection.Open();
                        object result = command.ExecuteScalar();
                        allowed = result != null && result != DBNull.Value && Convert.ToBoolean(result);
                        if (!allowed) reason = "This account is disabled or no longer has access. Sign in again or contact an administrator.";
                    }
                }
                catch (Exception)
                {
                    allowed = false;
                    reason = "Your access could not be verified. Check the database connection and try again.";
                }
            }

            if (allowed) return true;

            form.Shown += delegate
            {
                MessageBox.Show(reason, "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                form.Close();
            };
            return false;
        }
    }
}
