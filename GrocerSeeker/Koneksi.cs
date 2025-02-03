using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.SqlClient;

namespace GrocerSeeker
{
    internal class Koneksi
    {
        public SqlConnection GetConn()
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "Data Source=DESKTOP-3NBPQDA\\MSSQLSERVER01;Initial Catalog=grocerseeker;Integrated Security=True;Encrypt=False";
            return conn;
        }
    }
}
