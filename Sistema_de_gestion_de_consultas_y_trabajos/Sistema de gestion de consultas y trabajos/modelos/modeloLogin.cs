using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    internal class modeloLogin
    {
        private MySqlConnection miConexion;
        private string sql = "";
        private MySqlCommand comando;
        private MySqlDataReader reader;

        public usuario buscarUsuario(usuario u)
        {
            usuario usuarioResultante = null;
            conexion c = new conexion();
            miConexion = c.getConexion();
            miConexion.Open();

            sql = "Select * from usuarios where username = @user";

            comando = new MySqlCommand(sql, miConexion);
            comando.Parameters.AddWithValue("@user", u.NombreUsuario);
            reader = comando.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    usuarioResultante = new usuario();
                    usuarioResultante.NombreUsuario = reader["username"].ToString();
                    usuarioResultante.Contraseña = reader["contraseña"].ToString();;
                }
            }
            miConexion.Close();
            return usuarioResultante;
        }
    }
}
