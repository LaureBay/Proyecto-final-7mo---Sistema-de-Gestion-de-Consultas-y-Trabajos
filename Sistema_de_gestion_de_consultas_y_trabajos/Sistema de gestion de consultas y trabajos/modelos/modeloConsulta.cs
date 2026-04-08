using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class modeloConsulta
    {
        public List<consulta> listar()
        {
            List<consulta> lista = new List<consulta>();

            conexion c = new conexion();
            MySqlConnection con = c.getConexion();
            con.Open();

            string sql = @"SELECT c.id, c.emisor, c.receptor, c.via, c.fecha_hora, c.descripcion, CONCAT(p.nombre,' ',p.apellido) AS emisor_nombre, CONCAT(pr.nombre,' ',pr.apellido) AS receptor_nombre FROM consultas c INNER JOIN personas p ON c.emisor = p.id INNER JOIN equipo e ON c.receptor = e.id INNER JOIN personas pr ON e.id = pr.id";

            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                consulta cons = new consulta();

                cons.Id = reader.GetInt32("id");
                cons.Emisor = reader.GetInt32("emisor");
                cons.Receptor = reader.GetInt32("receptor");
                cons.Via = reader.GetString("via");
                cons.FechaHora = reader.GetDateTime("fecha_hora");
                cons.Descripcion = reader.GetString("descripcion");
                cons.EmisorNombre = reader.GetString("emisor_nombre");
                cons.ReceptorNombre = reader.GetString ("receptor_nombre");

                lista.Add(cons);
            }

            return lista;
        }

        public int agregar(consulta c)
        {
            conexion cx = new conexion();

            using (MySqlConnection con = cx.getConexion())
            {
                con.Open();

                string sql = @"INSERT INTO consultas (emisor, receptor, via, fecha_hora, descripcion) VALUES (@emisor, @receptor, @via, @fecha, @desc); SELECT LAST_INSERT_ID();";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@emisor", c.Emisor);
                    cmd.Parameters.AddWithValue("@receptor", c.Receptor);
                    cmd.Parameters.AddWithValue("@via", c.Via);
                    cmd.Parameters.AddWithValue("@fecha", c.FechaHora);
                    cmd.Parameters.AddWithValue("@desc", c.Descripcion);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool editar(consulta c)
        {
            conexion cx = new conexion();
            MySqlConnection con = cx.getConexion();
            con.Open();

            string sql = @"UPDATE consultas SET emisor=@emisor, receptor=@receptor, via=@via, fecha_hora=@fecha, descripcion=@desc WHERE id=@id";

            MySqlCommand cmd = new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@emisor", c.Emisor);
            cmd.Parameters.AddWithValue("@receptor", c.Receptor);
            cmd.Parameters.AddWithValue("@via", c.Via);
            cmd.Parameters.AddWithValue("@fecha", c.FechaHora);
            cmd.Parameters.AddWithValue("@desc", c.Descripcion);
            cmd.Parameters.AddWithValue("@id", c.Id);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
