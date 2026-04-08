using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class modeloSistemas
    {
        public List<sistema> listar()
        {
            List<sistema> sistemas = new List<sistema>();
            conexion c = new conexion();
            MySqlConnection miConexion = c.getConexion();
            miConexion.Open();
            string sql = "SELECT * FROM sistemas";
            MySqlCommand cmd = new MySqlCommand(sql, miConexion);
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                sistema s = new sistema();
                s.Id = reader.GetInt32("id");
                s.Titulo = reader.GetString("titulo");
                s.Descripcion = reader.GetString("descripcion");
                s.TipoBd = reader.GetString("tipo_bd");
                s.Lenguaje = reader.GetString("lenguaje");
                s.Ubicacion = reader.GetString("ubicacion_fuentes");
                s.Activo = reader.GetBoolean("activo");
                sistemas.Add(s);
            }
            return sistemas;
        }
        public void agregar(sistema s)
        {
            conexion c = new conexion();
            MySqlConnection miConexion = c.getConexion();
            miConexion.Open();
            string sql = "INSERT INTO sistemas (titulo, descripcion, tipo_bd, lenguaje, ubicacion_fuentes, activo) VALUES (@titulo, @descripcion, @tipobd, @lenguaje, @ubicacion, @activo)";
            MySqlCommand cmd = new MySqlCommand(sql, miConexion);
            cmd.Parameters.AddWithValue("@titulo", s.Titulo);
            cmd.Parameters.AddWithValue("@descripcion", s.Descripcion);
            cmd.Parameters.AddWithValue("@tipobd", s.TipoBd);
            cmd.Parameters.AddWithValue("@lenguaje", s.Lenguaje);
            cmd.Parameters.AddWithValue("@ubicacion", s.Ubicacion);
            cmd.Parameters.AddWithValue("@activo", s.Activo);
            cmd.ExecuteNonQuery();
        }
        public void editar(sistema s)
        {
            conexion c = new conexion();
            MySqlConnection miConexion = c.getConexion();
            miConexion.Open();
            string sql = "UPDATE sistemas SET titulo = @titulo, descripcion = @descripcion, tipo_bd = @tipobd, lenguaje = @lenguaje, ubicacion_fuentes = @ubicacion, activo = @activo WHERE id = @id";
            MySqlCommand cmd = new MySqlCommand(sql, miConexion);
            cmd.Parameters.AddWithValue("@titulo", s.Titulo);
            cmd.Parameters.AddWithValue("@descripcion", s.Descripcion);
            cmd.Parameters.AddWithValue("@tipobd", s.TipoBd);
            cmd.Parameters.AddWithValue("@lenguaje", s.Lenguaje);
            cmd.Parameters.AddWithValue("@ubicacion", s.Ubicacion);
            cmd.Parameters.AddWithValue("@activo", s.Activo);
            cmd.Parameters.AddWithValue("@id", s.Id);
            cmd.ExecuteNonQuery();
        }
    }
}
