using System;
using System.Data.SqlClient;

namespace teste1
{
    class Database
    {
        // Ta chaîne de connexion vers la base que tu as créée
        public static string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BiblioUniDB;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}