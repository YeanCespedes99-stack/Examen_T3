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
    public class HerramientaDAO
    {
        public List<Herramienta> Listado()
        {
            var lista = new List<Herramienta>();
            using (SqlConnection cn = ConexionDAO.GetCnx())
            using (SqlCommand cmd = new SqlCommand("dbo.usp_herramienta_listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        // Orden: idHer, desHer, medHer, idcategoria, NombreCategoria, preUni, stock
                        lista.Add(new Herramienta
                        {
                            idHer = dr.GetString(0),
                            desHer = dr.GetString(1),
                            medHer = dr.GetString(2),
                            idcategoria = dr.GetInt32(3),
                            NombreCategoria = dr.GetString(4),
                            preUni = dr.GetDecimal(5),
                            stock = dr.GetInt32(6)
                        });
                    }
                }
            }
            return lista;
        }

        public Herramienta BuscarPorId(string idHer)
        {
            using (SqlConnection cn = ConexionDAO.GetCnx())
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT h.idHer, h.desHer, h.medHer, h.idcategoria, c.NombreCategoria, h.preUni, h.stock
                FROM dbo.tb_herramienta h
                INNER JOIN dbo.tb_categorias c ON c.IdCategoria = h.idcategoria
                WHERE h.idHer = @id", cn))
            {
                cmd.CommandType = CommandType.Text; // (si te exigen SP, crea uno simple SELECT por id)
                cmd.Parameters.AddWithValue("@id", idHer);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Herramienta
                        {
                            idHer = dr.GetString(0),
                            desHer = dr.GetString(1),
                            medHer = dr.GetString(2),
                            idcategoria = dr.GetInt32(3),
                            NombreCategoria = dr.GetString(4),
                            preUni = dr.GetDecimal(5),
                            stock = dr.GetInt32(6)
                        };
                    }
                }
            }
            return null;
        }

        public string Agregar(Herramienta h)
        {
            using (SqlConnection cn = ConexionDAO.GetCnx())
            using (SqlCommand cmd = new SqlCommand("dbo.usp_herramienta_agregar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idHer", h.idHer);
                cmd.Parameters.AddWithValue("@desHer", h.desHer);
                cmd.Parameters.AddWithValue("@medHer", h.medHer);
                cmd.Parameters.AddWithValue("@idcategoria", h.idcategoria);
                cmd.Parameters.AddWithValue("@preUni", h.preUni);
                cmd.Parameters.AddWithValue("@stock", h.stock);

                cn.Open();
                cmd.ExecuteNonQuery();
                return "Herramienta registrada correctamente.";
            }
        }

        public string Actualizar(Herramienta h)
        {
            using (SqlConnection cn = ConexionDAO.GetCnx())
            using (SqlCommand cmd = new SqlCommand("dbo.usp_herramienta_actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idHer", h.idHer);
                cmd.Parameters.AddWithValue("@desHer", h.desHer);
                cmd.Parameters.AddWithValue("@medHer", h.medHer);
                cmd.Parameters.AddWithValue("@idcategoria", h.idcategoria);
                cmd.Parameters.AddWithValue("@preUni", h.preUni);
                cmd.Parameters.AddWithValue("@stock", h.stock);

                cn.Open();
                cmd.ExecuteNonQuery();
                return "Herramienta actualizada correctamente.";
            }
        }
    }
}