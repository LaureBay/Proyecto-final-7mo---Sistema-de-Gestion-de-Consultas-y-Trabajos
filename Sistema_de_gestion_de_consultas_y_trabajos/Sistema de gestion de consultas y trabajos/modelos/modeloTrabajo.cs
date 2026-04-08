using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class modeloTrabajo
    {
        public int agregar(trabajo t, List<int> responsables)
        {
            conexion c = new conexion();
            using (MySqlConnection con = c.getConexion())
            {
                con.Open();
                using (MySqlTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        string sql = @"INSERT INTO trabajos 
                        (consulta, sistema, descripcion, prioridad, estado, fecha_inicio, fecha_limite, fecha_fin)
                        VALUES 
                        (@consulta, @sistema, @descripcion, @prioridad, @estado, @inicio, @limite, @fin);
                        SELECT LAST_INSERT_ID();";

                        using (MySqlCommand cmd = new MySqlCommand(sql, con, trans))
                        {
                            cmd.Parameters.AddWithValue("@consulta", (object)t.Consulta ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@sistema", (object)t.Sistema ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@descripcion", t.Descripcion);
                            cmd.Parameters.AddWithValue("@prioridad", t.Prioridad);
                            cmd.Parameters.AddWithValue("@estado", t.Estado);
                            cmd.Parameters.AddWithValue("@inicio", (object)t.FechaInicio ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@limite", (object)t.FechaLimite ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@fin", (object)t.FechaFin ?? DBNull.Value);

                            int idTrabajo = Convert.ToInt32(cmd.ExecuteScalar());

                            foreach (int idEquipo in responsables)
                            {
                                string sqlResp = @"INSERT INTO responsables (trabajo, equipo) VALUES (@trabajo, @equipo)";
                                using (MySqlCommand cmdResp = new MySqlCommand(sqlResp, con, trans))
                                {
                                    cmdResp.Parameters.AddWithValue("@trabajo", idTrabajo);
                                    cmdResp.Parameters.AddWithValue("@equipo", idEquipo);
                                    cmdResp.ExecuteNonQuery();
                                }
                            }

                            trans.Commit();
                            return idTrabajo;
                        }
                    }
                    catch
                    {
                        trans.Rollback();
                        return 0;
                    }
                }
            }
        }

        public bool editar(trabajo t, List<int> responsables)
        {
            conexion c = new conexion();
            using (MySqlConnection con = c.getConexion())
            {
                con.Open();
                using (MySqlTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        string sql = @"UPDATE trabajos SET
                               consulta = @consulta,
                               sistema = @sistema,
                               descripcion = @descripcion,
                               prioridad = @prioridad,
                               estado = @estado,
                               fecha_inicio = @inicio,
                               fecha_limite = @limite,
                               fecha_fin = @fin
                               WHERE id = @id";

                        using (MySqlCommand cmd = new MySqlCommand(sql, con, trans))
                        {
                            cmd.Parameters.AddWithValue("@consulta", (object)t.Consulta ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@sistema", (object)t.Sistema ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@descripcion", t.Descripcion);
                            cmd.Parameters.AddWithValue("@prioridad", t.Prioridad);
                            cmd.Parameters.AddWithValue("@estado", t.Estado);
                            cmd.Parameters.AddWithValue("@inicio", (object)t.FechaInicio ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@limite", (object)t.FechaLimite ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@fin", (object)t.FechaFin ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@id", t.Id);

                            cmd.ExecuteNonQuery();
                        }

                        // Eliminar y volver a insertar responsables
                        string deleteResp = "DELETE FROM responsables WHERE trabajo = @id";
                        using (MySqlCommand cmdDelete = new MySqlCommand(deleteResp, con, trans))
                        {
                            cmdDelete.Parameters.AddWithValue("@id", t.Id);
                            cmdDelete.ExecuteNonQuery();
                        }

                        foreach (int idEquipo in responsables)
                        {
                            string insertResp = @"INSERT INTO responsables (trabajo, equipo) VALUES (@trabajo, @equipo)";
                            using (MySqlCommand cmdResp = new MySqlCommand(insertResp, con, trans))
                            {
                                cmdResp.Parameters.AddWithValue("@trabajo", t.Id);
                                cmdResp.Parameters.AddWithValue("@equipo", idEquipo);
                                cmdResp.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
        }

        public List<trabajo> listar()
        {
            List<trabajo> lista = new List<trabajo>();
            conexion c = new conexion();

            using (MySqlConnection con = c.getConexion())
            {
                con.Open();
                string sql = @"SELECT id, consulta, sistema, descripcion,
                              prioridad, estado,
                              fecha_inicio, fecha_limite, fecha_fin
                              FROM trabajos";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        trabajo t = new trabajo
                        {
                            Id = reader.GetInt32("id"),
                            Consulta = reader["consulta"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["consulta"]),
                            Sistema = reader["sistema"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["sistema"]),
                            Descripcion = reader.GetString("descripcion"),
                            Prioridad = reader.GetString("prioridad"),
                            Estado = reader.GetString("estado"),
                            FechaInicio = reader["fecha_inicio"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["fecha_inicio"]),
                            FechaLimite = reader["fecha_limite"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["fecha_limite"]),
                            FechaFin = reader["fecha_fin"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["fecha_fin"])
                        };
                        lista.Add(t);
                    }
                }
            }

            return lista;
        }

        public List<int> listarResponsables(int idTrabajo)
        {
            List<int> lista = new List<int>();
            conexion c = new conexion();

            using (MySqlConnection con = c.getConexion())
            {
                con.Open();
                string sql = "SELECT equipo FROM responsables WHERE trabajo = @id";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", idTrabajo);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(reader.GetInt32("equipo"));
                        }
                    }
                }
            }

            return lista;
        }
        public List<consulta> listarConsultasParaTrabajo()
        {
            List<consulta> lista = new List<consulta>();
            conexion c = new conexion();

            using (MySqlConnection con = c.getConexion())
            {
                con.Open();

                string sql = @"
                    SELECT c.id, c.emisor, c.receptor, c.via, c.fecha_hora, c.descripcion, 
                           CONCAT(p.nombre,' ',p.apellido) AS emisor_nombre, 
                           CONCAT(pr.nombre,' ',pr.apellido) AS receptor_nombre  
                    FROM consultas c
                    INNER JOIN personas p ON c.emisor = p.id
                    INNER JOIN equipo e ON c.receptor = e.id
                    INNER JOIN personas pr ON e.id = pr.id";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        consulta cons = new consulta
                        {
                            Id = reader.GetInt32("id"),
                            Emisor = reader.GetInt32("emisor"),
                            Receptor = reader.GetInt32("receptor"),
                            Via = reader.GetString("via"),
                            FechaHora = reader.GetDateTime("fecha_hora"),
                            Descripcion = reader.GetString("descripcion"),
                            EmisorNombre = reader.GetString("emisor_nombre"),
                            ReceptorNombre = reader.GetString("receptor_nombre")
                        };
                        lista.Add(cons);
                    }
                }
            }

            return lista;
        }
    }
}
