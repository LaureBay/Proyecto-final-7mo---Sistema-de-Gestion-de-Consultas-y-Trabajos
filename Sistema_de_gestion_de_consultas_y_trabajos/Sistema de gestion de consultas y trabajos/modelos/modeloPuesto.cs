using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class modeloPuesto
    {
        public List<puesto> listar()
        {
            List<puesto> puestos = new List<puesto>();

            conexion c = new conexion();
            MySqlConnection miConexion = c.getConexion();
            miConexion.Open();

            string sql = "SELECT * FROM puestos";
            MySqlCommand cmd = new MySqlCommand(sql, miConexion);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                puesto p = new puesto();
                p.Id = reader.GetInt32("id");
                p.Titulo = reader.GetString("titulo");
                puestos.Add(p);
            }
            return puestos;
        }

        public void agregar(puesto p)
        {
            conexion c = new conexion();
            MySqlConnection miConexion = c.getConexion();
            miConexion.Open();
            string sql = "INSERT INTO puestos (titulo) VALUES (@titulo)";
            MySqlCommand cmd = new MySqlCommand(sql, miConexion);
            cmd.Parameters.AddWithValue("@titulo", p.Titulo);
            cmd.ExecuteNonQuery();
        }
        public void editar(puesto p)
        {
            conexion c = new conexion();
            MySqlConnection miConexion = c.getConexion();
            miConexion.Open();
            string sql = "UPDATE puestos SET titulo = @titulo WHERE id = @id";
            MySqlCommand cmd = new MySqlCommand(sql, miConexion);
            cmd.Parameters.AddWithValue("@titulo", p.Titulo);
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.ExecuteNonQuery();
        }
        public void eliminar(int id)
        {
            conexion c = new conexion();
            MySqlConnection miConexion = c.getConexion();
            miConexion.Open();
            string sql = "DELETE FROM puestos WHERE id = @id";
            MySqlCommand cmd = new MySqlCommand(sql, miConexion);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
