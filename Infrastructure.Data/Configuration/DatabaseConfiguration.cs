using Application.Core.Repositories;
using MySql.Data.MySqlClient;
using System;
using System.Configuration;

namespace Infrastructure.Data.Configuration
{
    public class DatabaseConfiguration : IDatabaseConfiguration
    {
        private const string ConnectionStringName = "MySqlConnection";
        private string _connectionString;
        private string _providerName;

        public DatabaseConfiguration()
        {
            LoadConfiguration();
        }

        private void LoadConfiguration()
        {
            try
            {
                var connectionStringSettings = ConfigurationManager.ConnectionStrings[ConnectionStringName];

                if (connectionStringSettings == null)
                {
                    throw new ConfigurationErrorsException(
                        $"Connection string '{ConnectionStringName}' not found in configuration file.");
                }

                _connectionString = connectionStringSettings.ConnectionString;
                _providerName = connectionStringSettings.ProviderName ?? "MySql.Data.MySqlClient";

                if (string.IsNullOrWhiteSpace(_connectionString))
                {
                    throw new ConfigurationErrorsException(
                        $"Connection string '{ConnectionStringName}' is empty.");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Failed to load database configuration from App.config. " +
                    "Ensure the MySqlConnection connection string is defined.", ex);
            }
        }

        public string GetConnectionString()
        {
            return _connectionString;
        }

        public string GetProviderName()
        {
            return _providerName;
        }

        public string GetDatabaseName()
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder(_connectionString);
                return builder.Database;
            }
            catch
            {
                return "Unknown";
            }
        }

        public bool IsConnectionStringValid()
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder(_connectionString);
                return !string.IsNullOrWhiteSpace(builder.Server) &&
                       !string.IsNullOrWhiteSpace(builder.Database) &&
                       !string.IsNullOrWhiteSpace(builder.UserID);
            }
            catch
            {
                return false;
            }
        }

        public bool TestConnection()
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
