using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JARSM.Datacon;
using JARSM.Interface;
using JARSM.Model;


namespace JARSM.Datacon
{

        public class DataCon
        {
        private static readonly string ConnectionString =
        "server=localhost;user=root;password=1738;database=auto_repair_shop;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
    }

