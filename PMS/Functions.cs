using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Text;

namespace PMS
{
    class Functions
    {
        private SqlConnection con;
        private SqlCommand cmd;
        private string conStr;

        public Functions()
        {
            conStr = Database.ConnectionString;
            con = new SqlConnection(conStr);
            cmd = new SqlCommand();
            cmd.Connection = con;
        }

        // Method to get data from the database
        public DataTable GetData(string query, Dictionary<string, object> parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value);
                            }
                        }

                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            
                            sda.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception message for debugging
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return dt; // Always return a DataTable (empty if an error occurred)
        }



        //Execute a non-query (insert, update, delete) command
        public int setData(string query, Dictionary<string, object> parameters = null)
        {
            int cnt = 0;
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Clear previous parameters
                    cmd.Parameters.Clear();

                    // Add new parameters
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            // Use Add with parameter type if needed
                            cmd.Parameters.AddWithValue(param.Key, param.Value);
                        }
                    }

                    cnt = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return cnt;
        }

        public double GetCatalogPrice(int productId, double fallbackPrice)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(conStr))
                using (SqlCommand command = new SqlCommand("SELECT TOP 1 Price FROM dbo.mProduct WHERE pID=@id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = productId;
                    connection.Open();
                    object value = command.ExecuteScalar();
                    if (value != null && value != DBNull.Value)
                        return Convert.ToDouble(value);
                }
            }
            catch (SqlException)
            {
                // Preserve the built-in display price if the optional catalog is unavailable.
            }
            return fallbackPrice;
        }

        public string GetCatalogName(int productId, string fallbackName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(conStr))
                using (SqlCommand command = new SqlCommand("SELECT TOP 1 pName FROM dbo.mProduct WHERE pID=@id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = productId;
                    connection.Open();
                    object value = command.ExecuteScalar();
                    if (value != null && value != DBNull.Value && !String.IsNullOrWhiteSpace(Convert.ToString(value)))
                        return Convert.ToString(value);
                }
            }
            catch (SqlException)
            {
                // Keep the built-in product name if the optional catalog is unavailable.
            }
            return fallbackName;
        }

        public static string WrapCatalogName(string name, int maxCharactersPerLine)
        {
            if (String.IsNullOrWhiteSpace(name) || maxCharactersPerLine < 8)
                return name;

            StringBuilder result = new StringBuilder();
            string[] words = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int lineLength = 0;
            foreach (string word in words)
            {
                if (lineLength > 0 && lineLength + 1 + word.Length > maxCharactersPerLine)
                {
                    result.AppendLine();
                    lineLength = 0;
                }
                else if (lineLength > 0)
                {
                    result.Append(' ');
                    lineLength++;
                }
                result.Append(word);
                lineLength += word.Length;
            }
            return result.ToString();
        }

    }
}
