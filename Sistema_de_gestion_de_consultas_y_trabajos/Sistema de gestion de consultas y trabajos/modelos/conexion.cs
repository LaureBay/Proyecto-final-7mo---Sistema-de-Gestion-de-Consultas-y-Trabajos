using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    internal class conexion
    {
        private const string servidor = "server=127.0.0.1";
        private const string puerto = "port=3306";
        private const string username = "user=root";
        private const string password = "password=1234";
        private const string bd = "database=sgct-bdd";
        private String cadenaConexion;

        public conexion()
        {
            cadenaConexion = servidor + ";" + puerto + ";" + username
            + ";" + password + ";" + bd;
        }
        public MySqlConnection getConexion()
        {
            return new MySqlConnection(cadenaConexion);
        }
    }
}