using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    internal class controlLogin
    {
        public controlLogin() { }
        public bool validacion(usuario u)
        {
            modeloLogin m = new modeloLogin();
            if ((string.IsNullOrEmpty(u.NombreUsuario)) || (string.IsNullOrEmpty(u.Contraseña))) 
            {
                return false; 
            }
            else
            {
                usuario usuarioEncontrado = m.buscarUsuario(u);
                if (usuarioEncontrado != null)
                {
                    if (usuarioEncontrado.Contraseña == generarEncriptacionSHA1(u.Contraseña))
                    {
                        return true;
                    }
                    return false;
                }
                else
                {
                    return false;
                }
            }
        }
        private string generarEncriptacionSHA1(string cadena)
        {
            UTF8Encoding enc = new UTF8Encoding();
            byte[] data = enc.GetBytes(cadena);
            byte[] result;
            SHA1CryptoServiceProvider sha = new SHA1CryptoServiceProvider();
            result = sha.ComputeHash(data);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                if (result[i] < 16)
                    sb.Append("0");
                sb.Append(result[i].ToString("x"));
            }
            return sb.ToString();
        }
    }
}
