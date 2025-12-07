using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace SecondProjectLevel3
{
    public class Database
    {
        private static string connectionString =
            "server=localhost;database=OnlineCoursesDB;user=root;password=Rehabsayed_234;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
