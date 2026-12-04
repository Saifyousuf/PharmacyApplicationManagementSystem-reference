
using Microsoft.Data.SqlClient;
using System;


namespace PMS
{
    internal static class AdminPasswordSetup
    {
        public static void UpdateAdminPassword()
        {
            string username = "admin";
            string newPassword = "saif@saif";

            string connectionString =
                @"Server=SY\SQLEXPRESS;Database=PharmacyManagementSystem;Trusted_Connection=True;TrustServerCertificate=True;";

            // Generate PBKDF2 password hash
            string passwordHash = PasswordHasher.Hash(newPassword);

            string query = @"
                UPDATE dbo.Users
                SET PasswordHash = @PasswordHash
                WHERE Username = @Username
                  AND Role = 'Admin';";

            try
            {
                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@PasswordHash", passwordHash);

                        command.Parameters.AddWithValue(
                            "@Username", username);

                        int rows = command.ExecuteNonQuery();

                        if (rows == 1)
                        {
                            Console.WriteLine(
                                "Admin password updated successfully!");
                        }
                        else
                        {
                            Console.WriteLine(
                                "Admin account not found or multiple rows affected.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
