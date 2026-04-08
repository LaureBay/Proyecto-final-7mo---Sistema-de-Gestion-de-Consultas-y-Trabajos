using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class modeloEquipo
    {
        public List<equipo> listar()
        {
            List<equipo> equipos = new List<equipo>();
            conexion c = new conexion();
            MySqlConnection miConexion = c.getConexion();
            miConexion.Open();
            string sql = @"SELECT p.id, p.nombre, p.apellido, p.dni, p.telefono, p.mail, p.puesto, pu.titulo, e.activo FROM personas p INNER JOIN equipo e ON p.id = e.id INNER JOIN puestos pu ON p.puesto = pu.id";
            MySqlCommand cmd = new MySqlCommand(sql, miConexion);
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                equipo eq = new equipo();

                eq.Id = reader.GetInt32("id");
                eq.Nombre = reader.GetString("nombre");
                eq.Apellido = reader.GetString("apellido");
                eq.Dni = reader["dni"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["dni"]);
                eq.Telefono = reader.GetString("telefono");
                eq.Mail = reader.GetString("mail");
                eq.IdPuesto = reader.GetInt32("puesto");
                eq.Activo = reader.GetBoolean("activo");

                equipos.Add(eq);
            }
            return equipos;
        }

        public List<equipo> listarActivos()
        {
            List<equipo> lista = new List<equipo>();

            conexion c = new conexion();
            MySqlConnection con = c.getConexion();
            con.Open();

            string sql = @"SELECT e.id, p.nombre, p.apellido
                   FROM equipo e
                   INNER JOIN personas p ON e.id = p.id
                   WHERE e.activo = 1";

            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                equipo eq = new equipo();

                eq.Id = reader.GetInt32("id");
                eq.Nombre = reader.GetString("nombre");
                eq.Apellido = reader.GetString("apellido");

                lista.Add(eq);
            }

            return lista;
        }
        public bool agregar(equipo e)
        {
            conexion c = new conexion();
            MySqlConnection miConexion = c.getConexion();
            miConexion.Open();
            MySqlTransaction trans = miConexion.BeginTransaction();
            try
            {
                string sqlPers = @"INSERT INTO personas (nombre, apellido, dni, telefono, mail, puesto) VALUES (@nombre, @apellido, @dni, @telefono, @mail, @puesto); SELECT LAST_INSERT_ID();";
                MySqlCommand cmd = new MySqlCommand(sqlPers, miConexion, trans);
                cmd.Parameters.AddWithValue("@nombre", e.Nombre);
                cmd.Parameters.AddWithValue("@apellido", e.Apellido);
                cmd.Parameters.AddWithValue("@dni", e.Dni);
                cmd.Parameters.AddWithValue("@telefono", e.Telefono);
                cmd.Parameters.AddWithValue("@mail", e.Mail);
                cmd.Parameters.AddWithValue("@puesto", e.IdPuesto);
                int idPersona = Convert.ToInt32(cmd.ExecuteScalar());
                string sqlEq = @"INSERT INTO equipo (id, activo) VALUES (@id, @activo)";
                MySqlCommand cmdEq = new MySqlCommand(sqlEq, miConexion, trans);
                cmdEq.Parameters.AddWithValue("@id", idPersona);
                cmdEq.Parameters.AddWithValue("@activo", e.Activo);
                cmdEq.ExecuteNonQuery();
                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                return false;
            }
        }
        public bool editar(equipo e)
        {
            conexion c = new conexion();
            MySqlConnection con = c.getConexion();
            con.Open();

            MySqlTransaction trans = con.BeginTransaction();

            try
            {
                string sqlPers = @"UPDATE personas SET nombre = @nombre, apellido = @apellido, dni = @dni, telefono = @telefono, mail = @mail, puesto = @puesto WHERE id = @id";

                MySqlCommand cmdPers = new MySqlCommand(sqlPers, con, trans);

                cmdPers.Parameters.AddWithValue("@nombre", e.Nombre);
                cmdPers.Parameters.AddWithValue("@apellido", e.Apellido);
                cmdPers.Parameters.AddWithValue("@dni", e.Dni);
                cmdPers.Parameters.AddWithValue("@telefono", e.Telefono);
                cmdPers.Parameters.AddWithValue("@mail", e.Mail);
                cmdPers.Parameters.AddWithValue("@puesto", e.IdPuesto);
                cmdPers.Parameters.AddWithValue("@id", e.Id);

                cmdPers.ExecuteNonQuery();

                string sqlEq = @"UPDATE equipo SET activo = @activo WHERE id = @id";

                MySqlCommand cmdEq = new MySqlCommand(sqlEq, con, trans);

                cmdEq.Parameters.AddWithValue("@activo", e.Activo);
                cmdEq.Parameters.AddWithValue("@id", e.Id);

                cmdEq.ExecuteNonQuery();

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
