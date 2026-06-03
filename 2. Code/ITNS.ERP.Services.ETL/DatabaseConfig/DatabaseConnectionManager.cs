using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ETL.DatabaseConfig
{
   public  class DatabaseConnectionManager
    {
        private static readonly DatabaseConnectionManager _instance = new DatabaseConnectionManager();

        // SqlConnection object
        private SqlConnection _connection;
        // Private constructor to prevent external instantiation
        private DatabaseConnectionManager()
        {
            var connection = System.Configuration.ConfigurationManager.ConnectionStrings["DB_ETL"].ConnectionString;

            // Initialize the SqlConnection object here. For simplicity, connection string is hardcoded.
            _connection = new SqlConnection(connection);
        }
        // Public property to access the single instance
        public static DatabaseConnectionManager Instance
        {
            get
            {
                return _instance;
            }
        }
        // Method to open the connection
        public void OpenConnection()
        {
            if (_connection.State == System.Data.ConnectionState.Closed)
            {
                _connection.Open();
            }
        }
        // Method to close the connection
        public void CloseConnection()
        {
            if (_connection.State == System.Data.ConnectionState.Open)
            {
                _connection.Close();
            }
        }
        // Method to get the SqlConnection object for executing commands
        public SqlConnection GetConnection()
        {
            return _connection;
        }
    }
}
