using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace APPLICATION.HELPER
{
    internal class DatabaseHelper
    {
        private static string connectionString = "server = localhost; port = 3306; database = university_system2; user = root; password = root; ";
        /*"server=localhost;database=school_portal;uid=root;pwd=root;";*/

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
