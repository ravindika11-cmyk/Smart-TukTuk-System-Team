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
            "Data Source=WATHSARANI\\SQLEXPRESS;" +
            "Initial Catalog=SmartTukTukDB;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}

