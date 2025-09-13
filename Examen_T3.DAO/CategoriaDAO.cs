using Examen_T3.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_T3.DAO
{
    public class CategoriaDAO
    {
        public List<Categoria> Listado()
        {
            var lista = new List<Categoria>();
            using (SqlConnection cn = ConexionDAO.GetCnx())
            using (SqlCommand cmd = new SqlCommand("dbo.usp_categorias_listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Categoria
                        {
                            IdCategoria = dr.GetInt32(0),
                            NombreCategoria = dr.GetString(1)
                        });
                    }
                }
            }
            return lista;
        }
    }
}