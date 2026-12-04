using System;
using System.Configuration;

namespace PMS
{
    internal static class Database
    {
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["PMSConnectionString"];
                if (settings == null || String.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    throw new InvalidOperationException("PMSConnectionString is missing from PMS.exe.config.");
                }

                return settings.ConnectionString;
            }
        }
    }
}
