using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    internal class modeloRegistrarse
    {
        public bool insertarUsuario(usuario u)
        {
            conexion c = new conexion();
            MySqlConnection miConexion = c.getConexion();
            miConexion.Open();

            string sql = "INSERT INTO usuarios (username, contraseña) VALUES (@user, @pass)";
            MySqlCommand comando = new MySqlCommand(sql,miConexion);
            comando.Parameters.AddWithValue("@user", u.NombreUsuario);
            comando.Parameters.AddWithValue("@pass", u.Contraseña);

            int filas = comando.ExecuteNonQuery();
            miConexion.Close();
            return filas > 0;
        }
    }
}
