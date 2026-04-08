using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class modeloPersona
    {
        public List<persona> listarActivos()
        {
            List<persona> lista = new List<persona>();

            conexion c = new conexion();
            using (MySqlConnection con = c.getConexion())
            {
                con.Open();

                string sql = @"SELECT p.id, p.nombre, p.apellido FROM personas p INNER JOIN contactos c ON p.id = c.id WHERE c.activo = 1 UNION SELECT p.id, p.nombre, p.apellido FROM personas p INNER JOIN equipo e ON p.id = e.id WHERE e.activo = 1";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    persona p = new persona();
                    p.Id = reader.GetInt32("id");
                    p.Nombre = reader.GetString("nombre");
                    p.Apellido = reader.GetString("apellido");

                    lista.Add(p);
                }
            }

            return lista;
        }
    }
}
