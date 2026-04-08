using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    internal class usuario
    {
        private string nombreUsuario;
        private string contraseña;

        public usuario() { }
        public usuario (string usu, string contra)
        {
            NombreUsuario = usu;
            Contraseña= contra;
        }

        public string NombreUsuario { get => nombreUsuario; set => nombreUsuario = value; }
        public string Contraseña { get => contraseña; set => contraseña = value; }
    }
}
