using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Examen_T3.DAO
{
    public static class ConexionDAO      
    {
        private static readonly string _cnx =
            ConfigurationManager.ConnectionStrings["cnNegocios2023"].ConnectionString;

        public static SqlConnection GetCnx()
        {
            return new SqlConnection(_cnx);
        }
    }
}
