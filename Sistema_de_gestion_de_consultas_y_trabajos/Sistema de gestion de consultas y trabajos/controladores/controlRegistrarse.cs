using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    internal class controlRegistrarse
    {
        public bool registrar(usuario u, string confirmar)
        {
            if (string.IsNullOrEmpty(u.NombreUsuario) || string.IsNullOrEmpty(u.Contraseña) || string.IsNullOrEmpty(confirmar))
            {
                return false;
            }
            if (u.Contraseña != confirmar)
            {
                return false;
            }
            u.Contraseña = generarSHA1(u.Contraseña);
            modeloRegistrarse m = new modeloRegistrarse();
            return m.insertarUsuario(u);
        }
        private string generarSHA1(string cadena)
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
