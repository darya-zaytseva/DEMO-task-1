using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ComfortProducts
{
    public static class Database
    {
        private const string ConnectionString = @"Server=.\SQLEXPRESS;Database=FurnitureCompanyDB;Trusted_Connection=True;Connection Timeout=5;";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
