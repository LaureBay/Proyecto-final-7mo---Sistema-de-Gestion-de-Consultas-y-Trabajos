using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class modeloContacto
    {
        public List<contacto> listar()
        {
            List<contacto> contactos = new List<contacto>();

            conexion c = new conexion();
            MySqlConnection con = c.getConexion();
            con.Open();

            string sql = @" SELECT p.id, p.nombre, p.apellido, p.dni, p.telefono, p.mail, p.puesto, pu.titulo, c.activo FROM personas p INNER JOIN contactos c ON p.id = c.id INNER JOIN puestos pu ON p.puesto = pu.id";

            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                contacto ct = new contacto();

                ct.Id = reader.GetInt32("id");
                ct.Nombre = reader.GetString("nombre");
                ct.Apellido = reader.GetString("apellido");
                ct.Dni = reader["dni"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["dni"]);
                ct.Telefono = reader.GetString("telefono");
                ct.Mail = reader.GetString("mail");
                ct.IdPuesto = reader.GetInt32("puesto");
                ct.TituloPuesto = reader.GetString("titulo");
                ct.Activo = reader.GetBoolean("activo");

                contactos.Add(ct);
            }

            return contactos;
        }

        public bool agregar(contacto cto)
        {
            conexion c = new conexion();
            MySqlConnection con = c.getConexion();
            con.Open();
            MySqlTransaction trans = con.BeginTransaction();

            try
            {
                string sqlPers = @"INSERT INTO personas (nombre, apellido, dni, telefono, mail, puesto) VALUES (@nombre, @apellido, @dni, @telefono, @mail, @puesto); SELECT LAST_INSERT_ID();";

                MySqlCommand cmd = new MySqlCommand(sqlPers, con, trans);

                cmd.Parameters.AddWithValue("@nombre", cto.Nombre);
                cmd.Parameters.AddWithValue("@apellido", cto.Apellido);
                cmd.Parameters.AddWithValue("@dni", cto.Dni);
                cmd.Parameters.AddWithValue("@telefono", cto.Telefono);
                cmd.Parameters.AddWithValue("@mail", cto.Mail);
                cmd.Parameters.AddWithValue("@puesto", cto.IdPuesto);

                int idPersona = Convert.ToInt32(cmd.ExecuteScalar());

                string sqlCont = @"INSERT INTO contactos (id, activo) VALUES (@id, @activo)";

                MySqlCommand cmdCont = new MySqlCommand(sqlCont, con, trans);
                cmdCont.Parameters.AddWithValue("@id", idPersona);
                cmdCont.Parameters.AddWithValue("@activo", cto.Activo);

                cmdCont.ExecuteNonQuery();

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                return false;
            }
        }

        public bool editar(contacto cto)
        {
            conexion c = new conexion();
            MySqlConnection con = c.getConexion();
            con.Open();
            MySqlTransaction trans = con.BeginTransaction();

            try
            {
                string sqlPers = @"UPDATE personas SET nombre = @nombre, apellido = @apellido, dni = @dni, telefono = @telefono, mail = @mail, puesto = @puesto WHERE id = @id";

                MySqlCommand cmdPers = new MySqlCommand(sqlPers, con, trans);

                cmdPers.Parameters.AddWithValue("@nombre", cto.Nombre);
                cmdPers.Parameters.AddWithValue("@apellido", cto.Apellido);
                cmdPers.Parameters.AddWithValue("@dni", cto.Dni);
                cmdPers.Parameters.AddWithValue("@telefono", cto.Telefono);
                cmdPers.Parameters.AddWithValue("@mail", cto.Mail);
                cmdPers.Parameters.AddWithValue("@puesto", cto.IdPuesto);
                cmdPers.Parameters.AddWithValue("@id", cto.Id);

                cmdPers.ExecuteNonQuery();

                string sqlCont = @"UPDATE contactos SET activo = @activo WHERE id = @id";

                MySqlCommand cmdCont = new MySqlCommand(sqlCont, con, trans);
                cmdCont.Parameters.AddWithValue("@activo", cto.Activo);
                cmdCont.Parameters.AddWithValue("@id", cto.Id);

                cmdCont.ExecuteNonQuery();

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
