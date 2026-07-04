using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace SmartTukTukSystem.Database
{
    public class DBConnection
    {
        private string connectionString =
            "Data Source=192.168.56.1\\SQLEXPRESS;" +
            "Initial Catalog=SmartTukTukDB;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}

